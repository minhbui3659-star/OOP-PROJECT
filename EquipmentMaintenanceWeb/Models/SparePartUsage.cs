using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>Dòng phụ tùng đã xuất (Composition).</summary>
public class SparePartUsage : IValidatable
{
    /// <summary>Tạo mới và đọc từ JSON.</summary>
    [JsonConstructor]
    public SparePartUsage(string sparePartId, int quantity, decimal unitPriceAtIssue)
    {
        SparePartId = sparePartId;
        Quantity = quantity;
        UnitPriceAtIssue = unitPriceAtIssue;
        Validate();
    }

    public string SparePartId { get; private set; }

    public int Quantity { get; private set; }

    /// <summary>Đơn giá chốt lúc xuất kho.</summary>
    public decimal UnitPriceAtIssue { get; private set; }

    /// <summary>Thành tiền, tính ra, không lưu.</summary>
    [JsonIgnore]
    public decimal LineTotal => Quantity * UnitPriceAtIssue;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(SparePartId))
        {
            throw new DomainValidationException("Mã phụ tùng trên dòng xuất không được để trống.");
        }

        if (Quantity <= 0)
        {
            throw new DomainValidationException("Số lượng phụ tùng xuất phải lớn hơn 0.");
        }

        if (UnitPriceAtIssue <= 0)
        {
            throw new DomainValidationException("Đơn giá phụ tùng lúc xuất phải lớn hơn 0.");
        }
    }
}
