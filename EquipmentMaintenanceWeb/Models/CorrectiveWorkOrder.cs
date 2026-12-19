using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Lệnh sửa chữa, sinh tự động khi báo hỏng (QT-06). Không có Severity (Severity nằm ở BreakdownReport).
/// </summary>
public class CorrectiveWorkOrder : WorkOrder
{
    /// <summary>
    /// Constructor tạo mới: Status = New, chưa có kỹ thuật viên.
    /// </summary>
    public CorrectiveWorkOrder(string id, string equipmentId, DateOnly createdDate, DateOnly dueDate, string breakdownReportId)
        : base(id, equipmentId, null, createdDate, dueDate, null, WorkOrderStatus.New, null)
    {
        BreakdownReportId = breakdownReportId;
        Validate();
    }

    /// <summary>
    /// Constructor đọc JSON: nhận đủ thuộc tính đã lưu (kể cả Status, usedParts).
    /// </summary>
    [JsonConstructor]
    internal CorrectiveWorkOrder(string id, string equipmentId, string? technicianId, DateOnly createdDate,
        DateOnly dueDate, DateOnly? completedDate, WorkOrderStatus status,
        IReadOnlyCollection<SparePartUsage>? usedParts, string breakdownReportId)
        : base(id, equipmentId, technicianId, createdDate, dueDate, completedDate, status, usedParts)
    {
        BreakdownReportId = breakdownReportId;
        Validate();
    }

    public string BreakdownReportId { get; private set; }

    public override string GetSourceReference() => $"Phiếu báo hỏng {BreakdownReportId}";

    public override string GetOrderTypeName() => "Sửa chữa";

    public override void Validate()
    {
        base.Validate();

        if (string.IsNullOrWhiteSpace(BreakdownReportId))
        {
            throw new DomainValidationException("Lệnh sửa chữa phải gắn với một phiếu báo hỏng.");
        }
    }
}
