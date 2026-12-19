using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Phụ tùng tiêu hao (D5).
/// </summary>
public class SparePart : IEntity, IValidatable
{
    /// <summary>
    /// Dùng cho cả tạo mới và đọc JSON (cùng danh sách tham số).
    /// </summary>
    [JsonConstructor]
    public SparePart(string id, string name, decimal unitPrice, int stockQuantity, int minimumStockLevel, string supplierId)
    {
        Id = id;
        Name = name;
        UnitPrice = unitPrice;
        StockQuantity = stockQuantity;
        MinimumStockLevel = minimumStockLevel;
        SupplierId = supplierId;
        Validate();
    }

    public string Id { get; private set; }

    public string Name { get; private set; }

    public decimal UnitPrice { get; private set; }

    /// <summary>Tồn kho, luôn ≥ 0.</summary>
    public int StockQuantity { get; private set; }

    /// <summary>Ngưỡng cảnh báo tồn thấp (F1.4.3).</summary>
    public int MinimumStockLevel { get; private set; }

    public string SupplierId { get; private set; }

    public bool HasEnoughStock(int quantity) => quantity <= StockQuantity;

    /// <summary>
    /// QT-03: không xuất vượt tồn kho.
    /// </summary>
    public void DeductStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainValidationException("Số lượng xuất phải lớn hơn 0.");
        }

        if (quantity > StockQuantity)
        {
            throw new InsufficientSparePartException(
                $"Phụ tùng {Name} chỉ còn {StockQuantity}, không đủ {quantity}");
        }

        StockQuantity -= quantity;
    }

    /// <summary>
    /// UC-06: nhập kho.
    /// </summary>
    public void AddStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainValidationException("Số lượng nhập phải lớn hơn 0.");
        }

        StockQuantity += quantity;
    }

    /// <summary>
    /// F1.4.3: tồn kho dưới ngưỡng tối thiểu.
    /// </summary>
    public bool IsBelowMinimum() => StockQuantity < MinimumStockLevel;

    /// <summary>
    /// Sửa thông tin phụ tùng, không đổi StockQuantity.
    /// </summary>
    public void UpdateDetails(string name, decimal unitPrice, int minimumStockLevel, string supplierId)
    {
        Name = name;
        UnitPrice = unitPrice;
        MinimumStockLevel = minimumStockLevel;
        SupplierId = supplierId;
        Validate();
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id))
        {
            throw new DomainValidationException("Mã phụ tùng không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new DomainValidationException("Tên phụ tùng không được để trống.");
        }

        if (UnitPrice <= 0)
        {
            throw new DomainValidationException("Đơn giá phụ tùng phải lớn hơn 0.");
        }

        if (StockQuantity < 0)
        {
            throw new DomainValidationException("Tồn kho không được âm.");
        }

        if (MinimumStockLevel < 0)
        {
            throw new DomainValidationException("Mức tồn tối thiểu không được âm.");
        }

        if (string.IsNullOrWhiteSpace(SupplierId))
        {
            throw new DomainValidationException("Nhà cung cấp phụ tùng không được để trống.");
        }
    }
}
