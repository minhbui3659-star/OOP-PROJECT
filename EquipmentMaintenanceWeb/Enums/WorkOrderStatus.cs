namespace EquipmentMaintenanceWeb.Enums;

/// <summary>
/// Trạng thái lệnh công việc (D3). QT-02: New → Assigned → InProgress → Completed,
/// hoặc sang Cancelled từ New/Assigned.
/// </summary>
public enum WorkOrderStatus
{
    New,
    Assigned,
    InProgress,
    Completed,
    Cancelled
}
