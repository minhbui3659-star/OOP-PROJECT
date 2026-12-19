using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// QT-05 (Strategy): cách tính ngày bảo trì kế tiếp theo kiểu chu kỳ của lịch.
/// </summary>
public interface IScheduleCalculationStrategy
{
    ScheduleCycleType CycleType { get; }

    DateOnly CalculateNextDueDate(DateOnly completedDate, int cycleValue, EquipmentAsset equipment);
}
