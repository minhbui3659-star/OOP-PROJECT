namespace EquipmentMaintenanceWeb.Enums;

/// <summary>
/// Kiểu chu kỳ của lịch bảo trì (D2), dùng để chọn chiến lược tính NextDueDate (QT-05).
/// </summary>
public enum ScheduleCycleType
{
    ByDays,
    ByOperatingHours
}
