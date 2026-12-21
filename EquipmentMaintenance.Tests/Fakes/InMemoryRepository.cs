using System.Text.Json;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Repositories;

namespace EquipmentMaintenance.Tests.Fakes;

/// <summary>Kho giả trong bộ nhớ, hành vi như JsonRepository.</summary>
public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    public InMemoryRepository(params T[] items)
    {
        foreach (var item in items)
        {
            Add(item);
        }
    }

    /// <summary>Nội dung "file", dùng để so trước và sau.</summary>
    public string Json { get; private set; } = "[]";

    public IReadOnlyList<T> GetAll() => ReadAll();

    public T? GetById(string id) => ReadAll().FirstOrDefault(e => e.Id == id);

    public void Add(T entity)
    {
        var items = ReadAll();
        if (items.Any(e => e.Id == entity.Id))
        {
            throw new DomainValidationException($"Mã {entity.Id} đã tồn tại.");
        }

        items.Add(entity);
        WriteAll(items);
    }

    public void Update(T entity)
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

    public void Delete(string id)
    {
        var items = ReadAll();
        if (items.RemoveAll(e => e.Id == id) == 0)
        {
            throw new DomainValidationException($"Không tìm thấy mã {id}.");
        }

        WriteAll(items);
    }

    /// <summary>Mỗi lần đọc trả bản sao mới.</summary>
    private List<T> ReadAll()
        => JsonSerializer.Deserialize<List<T>>(Json, JsonRepository<T>.SerializerOptions) ?? [];

    private void WriteAll(List<T> items)
        => Json = JsonSerializer.Serialize(items, JsonRepository<T>.SerializerOptions);
}
