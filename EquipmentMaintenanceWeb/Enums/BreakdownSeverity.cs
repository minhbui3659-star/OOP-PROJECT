namespace EquipmentMaintenanceWeb.Enums;

/// <summary>
/// Mức độ nghiêm trọng của phiếu báo hỏng (D6). Quyết định hạn lệnh sửa chữa:
/// Critical 1 ngày, High 2, Medium 3, Low 7.
/// </summary>
public enum BreakdownSeverity
{
    Low,
    Medium,
    High,
    Critical
}
