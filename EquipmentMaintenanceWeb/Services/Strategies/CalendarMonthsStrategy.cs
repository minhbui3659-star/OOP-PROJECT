using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services.Strategies;

/// <summary>QT-05: tính theo tháng dương lịch.</summary>
public class CalendarMonthsStrategy : IScheduleCalculationStrategy
{
    public ScheduleCycleType CycleType => ScheduleCycleType.ByCalendarMonths;

    /// <summary>Tháng thiếu ngày thì lùi về ngày cuối tháng.</summary>
    public DateOnly CalculateNextDueDate(DateOnly completedDate, int cycleValue, EquipmentAsset equipment)
        => completedDate.AddMonths(cycleValue);
}
