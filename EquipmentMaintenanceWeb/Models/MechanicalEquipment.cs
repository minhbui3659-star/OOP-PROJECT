using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Thiết bị cơ khí: thêm tải trọng (kg).
/// </summary>
public class MechanicalEquipment : EquipmentAsset
{
    /// <summary>
    /// Constructor tạo mới: Status = Active, kiểm tra ngày lắp đặt so với today.
    /// </summary>
    public MechanicalEquipment(string id, string name, string locationId, string supplierId,
        DateOnly installedDate, int operatingHours, double averageDailyHours,
        double loadCapacityKg, DateOnly today)
        : base(id, name, locationId, supplierId, installedDate, EquipmentStatus.Active, operatingHours, averageDailyHours)
    {
        LoadCapacityKg = loadCapacityKg;
        EnsureInstalledDateNotInFuture(today);
        Validate();
    }

    /// <summary>
    /// Constructor đọc JSON: nhận đủ thuộc tính đã lưu (kể cả Status).
    /// </summary>
    [JsonConstructor]
    internal MechanicalEquipment(string id, string name, string locationId, string supplierId,
        DateOnly installedDate, EquipmentStatus status, int operatingHours, double averageDailyHours,
        double loadCapacityKg)
        : base(id, name, locationId, supplierId, installedDate, status, operatingHours, averageDailyHours)
    {
        LoadCapacityKg = loadCapacityKg;
        Validate();
    }

    public double LoadCapacityKg { get; private set; }

    public override string GetTechnicalSummary() => $"Cơ khí: tải {LoadCapacityKg} kg";

    public override void Validate()
    {
        base.Validate();

        if (!(LoadCapacityKg > 0))
        {
            throw new DomainValidationException("Tải trọng thiết bị cơ khí phải lớn hơn 0.");
        }
    }
}
