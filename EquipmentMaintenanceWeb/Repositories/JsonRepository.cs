using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Options;
using Microsoft.Extensions.Options;

namespace EquipmentMaintenanceWeb.Repositories;

/// <summary>
/// Tầng 4: lưu một kho dữ liệu (D1..D6, Locations, Suppliers) vào một file JSON.
/// Thực thi IRepository&lt;T&gt; khai báo ở Tầng 3 (DIP).
/// Mỗi lần đọc đều đọc lại file và trả về đối tượng mới, không giữ cache dùng chung.
/// </summary>
public class JsonRepository<T> : IRepository<T> where T : class, IEntity
{
    /// <summary>Bảng tra tên file theo kiểu dữ liệu (SPEC §7).</summary>
    private static readonly IReadOnlyDictionary<Type, string> FileNames = new Dictionary<Type, string>
    {
        [typeof(EquipmentAsset)] = "EquipmentAssets.json",           // D1
        [typeof(MaintenanceSchedule)] = "MaintenanceSchedules.json", // D2
        [typeof(WorkOrder)] = "WorkOrders.json",                     // D3
        [typeof(Technician)] = "Technicians.json",                   // D4
        [typeof(SparePart)] = "SpareParts.json",                     // D5
        [typeof(BreakdownReport)] = "BreakdownReports.json",         // D6
        [typeof(Location)] = "Locations.json",
        [typeof(Supplier)] = "Suppliers.json",
    };

    /// <summary>
    /// Cấu hình JSON dùng chung (cả lớp giả InMemoryRepository trong project test cũng dùng).
    /// </summary>
    public static JsonSerializerOptions SerializerOptions { get; } = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = null,
        Converters = { new JsonStringEnumConverter() },
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly object _lock = new();
    private readonly string _filePath;

    public JsonRepository(IOptions<MaintenanceOptions> options)
    {
        if (!FileNames.TryGetValue(typeof(T), out var fileName))
        {
            throw new InvalidOperationException($"Chưa khai báo file JSON cho kiểu {typeof(T).Name}.");
        }

        // DataDirectory tương đối thì ghép với thư mục chứa file chạy; tuyệt đối thì giữ nguyên.
        var directory = Path.Combine(AppContext.BaseDirectory, options.Value.DataDirectory);
        Directory.CreateDirectory(directory);
        _filePath = Path.Combine(directory, fileName);
    }

    public IReadOnlyList<T> GetAll()
    {
        lock (_lock)
        {
            return ReadAll();
        }
    }

    public T? GetById(string id)
    {
        lock (_lock)
        {
            return ReadAll().FirstOrDefault(e => e.Id == id);
        }
    }

    public void Add(T entity)
    {
        lock (_lock)
        {
            var items = ReadAll();
            if (items.Any(e => e.Id == entity.Id))
            {
                throw new DomainValidationException($"Mã {entity.Id} đã tồn tại.");
            }

            items.Add(entity);
            WriteAll(items);
        }
    }

    public void Update(T entity)
    {
        lock (_lock)
        {
            var items = ReadAll();
            var index = items.FindIndex(e => e.Id == entity.Id);
            if (index < 0)
            {
                throw new DomainValidationException($"Không tìm thấy mã {entity.Id}.");
            }

            items[index] = entity;
            WriteAll(items);
        }
    }

    public void Delete(string id)
    {
        lock (_lock)
        {
            var items = ReadAll();
            if (items.RemoveAll(e => e.Id == id) == 0)
            {
                throw new DomainValidationException($"Không tìm thấy mã {id}.");
            }

            WriteAll(items);
        }
    }

    /// <summary>
    /// Đọc file và deserialize thành danh sách đối tượng mới. File chưa có → danh sách rỗng.
    /// JsonException hoặc lỗi bất biến (constructor JSON gọi Validate()) được để đi lên.
    /// Chỉ gọi bên trong lock.
    /// </summary>
    private List<T> ReadAll()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<T>>(json, SerializerOptions) ?? [];
    }

    /// <summary>
    /// Ghi cả danh sách ra file tạm rồi thay file thật, tránh hỏng file nếu ghi dở.
    /// Khai báo kiểu List&lt;T&gt; để System.Text.Json ghi "$type" cho lớp con.
    /// Chỉ gọi bên trong lock.
    /// </summary>
    private void WriteAll(List<T> items)
    {
        var json = JsonSerializer.Serialize(items, SerializerOptions);
        var tempPath = _filePath + ".tmp";
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, _filePath, overwrite: true);
    }
}
