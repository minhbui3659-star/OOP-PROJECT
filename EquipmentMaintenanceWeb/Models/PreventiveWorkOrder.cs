using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Lệnh bảo trì định kỳ, sinh từ lịch bảo trì (F1.2.3).
/// </summary>
public class PreventiveWorkOrder : WorkOrder
{
    /// <summary>
    /// Constructor tạo mới: Status = New, chưa có kỹ thuật viên.
    /// </summary>
    public PreventiveWorkOrder(string id, string equipmentId, DateOnly createdDate, DateOnly dueDate, string scheduleId)
        : base(id, equipmentId, null, createdDate, dueDate, null, WorkOrderStatus.New, null)
    {
        ScheduleId = scheduleId;
        Validate();
    }

    /// <summary>
    /// Constructor đọc JSON: nhận đủ thuộc tính đã lưu (kể cả Status, usedParts).
    /// </summary>
    [JsonConstructor]
    internal PreventiveWorkOrder(string id, string equipmentId, string? technicianId, DateOnly createdDate,
        DateOnly dueDate, DateOnly? completedDate, WorkOrderStatus status,
        IReadOnlyCollection<SparePartUsage>? usedParts, string scheduleId)
        : base(id, equipmentId, technicianId, createdDate, dueDate, completedDate, status, usedParts)
    {
        ScheduleId = scheduleId;
        Validate();
    }

    public string ScheduleId { get; private set; }

    public override string GetSourceReference() => $"Lịch bảo trì {ScheduleId}";

    public override string GetOrderTypeName() => "Bảo trì định kỳ";

    public override void Validate()
    {
        base.Validate();

        if (string.IsNullOrWhiteSpace(ScheduleId))
        {
            throw new DomainValidationException("Lệnh bảo trì định kỳ phải gắn với một lịch bảo trì.");
        }
    }
}
