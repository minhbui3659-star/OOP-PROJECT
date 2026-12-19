using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Kỹ thuật viên (D4).
/// </summary>
public class Technician : IEntity, IValidatable
{
    /// <summary>
    /// Dùng cho cả tạo mới và đọc JSON (cùng danh sách tham số).
    /// </summary>
    [JsonConstructor]
    public Technician(string id, string fullName, string specialty)
    {
        Id = id;
        FullName = fullName;
        Specialty = specialty;
        Validate();
    }

    public string Id { get; private set; }

    public string FullName { get; private set; }

    /// <summary>Chuyên môn, ví dụ "Điện", "Cơ khí".</summary>
    public string Specialty { get; private set; }

    public void UpdateDetails(string fullName, string specialty)
    {
        FullName = fullName;
        Specialty = specialty;
        Validate();
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id))
        {
            throw new DomainValidationException("Mã kỹ thuật viên không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(FullName))
        {
            throw new DomainValidationException("Họ tên kỹ thuật viên không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(Specialty))
        {
            throw new DomainValidationException("Chuyên môn kỹ thuật viên không được để trống.");
        }
    }
}
