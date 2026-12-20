using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services.Strategies;

/// <summary>QT-05: tính theo ngày.</summary>
public class CalendarDaysStrategy : IScheduleCalculationStrategy
{
    public ScheduleCycleType CycleType => ScheduleCycleType.ByDays;

    public DateOnly CalculateNextDueDate(DateOnly completedDate, int cycleValue, EquipmentAsset equipment)
        => completedDate.AddDays(cycleValue);
}
