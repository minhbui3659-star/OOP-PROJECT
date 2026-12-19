using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Thiết bị điện: thêm công suất (kW) và điện áp (V).
/// </summary>
public class ElectricalEquipment : EquipmentAsset
{
    /// <summary>
    /// Constructor tạo mới: Status = Active, kiểm tra ngày lắp đặt so với today.
    /// </summary>
    public ElectricalEquipment(string id, string name, string locationId, string supplierId,
        DateOnly installedDate, int operatingHours, double averageDailyHours,
        double powerRatingKw, int voltageV, DateOnly today)
        : base(id, name, locationId, supplierId, installedDate, EquipmentStatus.Active, operatingHours, averageDailyHours)
    {
        PowerRatingKw = powerRatingKw;
        VoltageV = voltageV;
        EnsureInstalledDateNotInFuture(today);
        Validate();
    }

    /// <summary>
    /// Constructor đọc JSON: nhận đủ thuộc tính đã lưu (kể cả Status).
    /// </summary>
    [JsonConstructor]
    internal ElectricalEquipment(string id, string name, string locationId, string supplierId,
        DateOnly installedDate, EquipmentStatus status, int operatingHours, double averageDailyHours,
        double powerRatingKw, int voltageV)
        : base(id, name, locationId, supplierId, installedDate, status, operatingHours, averageDailyHours)
    {
        PowerRatingKw = powerRatingKw;
        VoltageV = voltageV;
        Validate();
    }

    public double PowerRatingKw { get; private set; }

    public int VoltageV { get; private set; }

    public override string GetTechnicalSummary() => $"Điện: {PowerRatingKw} kW, {VoltageV} V";

    public override void Validate()
    {
        base.Validate();

        if (!(PowerRatingKw > 0))
        {
            throw new DomainValidationException("Công suất thiết bị điện phải lớn hơn 0.");
        }

        if (VoltageV <= 0)
        {
            throw new DomainValidationException("Điện áp thiết bị điện phải lớn hơn 0.");
        }
    }
}
