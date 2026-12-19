using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// F1.1.2: thêm, sửa kỹ thuật viên.
/// </summary>
public interface ITechnicianService
{
    IReadOnlyList<Technician> GetAll();

    /// <summary>Không tìm thấy → DomainValidationException.</summary>
    Technician GetById(string id);

    void Create(string id, string fullName, string specialty);

    void Update(string id, string fullName, string specialty);
}
