using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// F1.1.1 (UC-01): thêm, sửa, thanh lý thiết bị.
/// </summary>
public interface IEquipmentService
{
    IReadOnlyList<EquipmentAsset> GetAll();

    /// <summary>Không tìm thấy → DomainValidationException.</summary>
    EquipmentAsset GetById(string id);

    void CreateElectrical(string id, string name, string locationId, string supplierId, DateOnly installedDate,
                          int operatingHours, double averageDailyHours, double powerRatingKw, int voltageV);

    void CreateMechanical(string id, string name, string locationId, string supplierId, DateOnly installedDate,
                          int operatingHours, double averageDailyHours, double loadCapacityKg);

    void Update(string id, string name, string locationId, string supplierId, int operatingHours, double averageDailyHours);

    /// <summary>Còn lệnh New/Assigned/InProgress → InvalidEquipmentException.</summary>
    void Decommission(string id);
}
