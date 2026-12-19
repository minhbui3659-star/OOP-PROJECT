using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Nhà cung cấp thiết bị và phụ tùng (kho phụ Suppliers.json).
/// </summary>
public class Supplier : IEntity, IValidatable
{
    /// <summary>
    /// Dùng cho cả tạo mới và đọc JSON (cùng danh sách tham số).
    /// </summary>
    [JsonConstructor]
    public Supplier(string id, string name, string phoneNumber)
    {
        Id = id;
        Name = name;
        PhoneNumber = phoneNumber;
        Validate();
    }

    public string Id { get; private set; }

    public string Name { get; private set; }

    public string PhoneNumber { get; private set; }

    public void UpdateDetails(string name, string phoneNumber)
    {
        Name = name;
        PhoneNumber = phoneNumber;
        Validate();
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id))
        {
            throw new DomainValidationException("Mã nhà cung cấp không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new DomainValidationException("Tên nhà cung cấp không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(PhoneNumber))
        {
            throw new DomainValidationException("Số điện thoại nhà cung cấp không được để trống.");
        }
    }
}
