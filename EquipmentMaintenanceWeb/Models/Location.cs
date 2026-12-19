using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Vị trí đặt thiết bị (kho phụ Locations.json).
/// </summary>
public class Location : IEntity, IValidatable
{
    /// <summary>
    /// Dùng cho cả tạo mới và đọc JSON (cùng danh sách tham số).
    /// </summary>
    [JsonConstructor]
    public Location(string id, string name, string department)
    {
        Id = id;
        Name = name;
        Department = department;
        Validate();
    }

    public string Id { get; private set; }

    public string Name { get; private set; }

    public string Department { get; private set; }

    public void UpdateDetails(string name, string department)
    {
        Name = name;
        Department = department;
        Validate();
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id))
        {
            throw new DomainValidationException("Mã vị trí không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new DomainValidationException("Tên vị trí không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(Department))
        {
            throw new DomainValidationException("Bộ phận quản lý vị trí không được để trống.");
        }
    }
}
