using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// F1.2.x: lập lịch bảo trì (UC-02), tra cứu lịch đến hạn, sinh lệnh bảo trì từ lịch.
/// </summary>
public interface IScheduleService
{
    IReadOnlyList<MaintenanceSchedule> GetAll();

    /// <summary>Không tìm thấy → DomainValidationException.</summary>
    MaintenanceSchedule GetById(string id);

    /// <summary>F1.2.1, QT-01, QT-05. Trả Id lịch.</summary>
    string CreateSchedule(string equipmentId, ScheduleCycleType cycleType, int cycleValue);

    /// <summary>F1.2.2: dùng DueSoonDays.</summary>
    IReadOnlyList<MaintenanceSchedule> GetDueSchedules(DateOnly today);

    /// <summary>F1.2.3, QT-01 (Factory Method). Trả Id lệnh.</summary>
    string GeneratePreventiveWorkOrder(string scheduleId);
}
