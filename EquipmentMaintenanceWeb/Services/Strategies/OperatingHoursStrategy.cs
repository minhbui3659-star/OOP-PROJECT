using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services.Strategies;

/// <summary>QT-05: tính theo giờ vận hành.</summary>
public class OperatingHoursStrategy : IScheduleCalculationStrategy
{
    public ScheduleCycleType CycleType => ScheduleCycleType.ByOperatingHours;

    /// <summary>Làm tròn xuống, tối thiểu 1 ngày.</summary>
    public DateOnly CalculateNextDueDate(DateOnly completedDate, int cycleValue, EquipmentAsset equipment)
    {
        var days = Math.Max(1, (int)Math.Floor(cycleValue / equipment.AverageDailyHours));
        return completedDate.AddDays(days);
    }
}
