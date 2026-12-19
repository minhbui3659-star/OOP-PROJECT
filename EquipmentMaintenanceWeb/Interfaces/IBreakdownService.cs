using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// Kết quả gửi phiếu báo hỏng: mã phiếu và mã lệnh sửa chữa vừa sinh.
/// </summary>
public record BreakdownSubmissionResult(string BreakdownReportId, string WorkOrderId);

/// <summary>
/// F1.3.1 (UC-03): báo hỏng thiết bị.
/// </summary>
public interface IBreakdownService
{
    IReadOnlyList<BreakdownReport> GetAll();

    /// <summary>Không tìm thấy → DomainValidationException.</summary>
    BreakdownReport GetById(string id);

    string? GetWorkOrderIdForReport(string breakdownReportId);

    /// <summary>UC-03: QT-01, QT-08, QT-06 (Factory Method).</summary>
    BreakdownSubmissionResult SubmitBreakdownReport(string equipmentId, string reportedBy,
                                                    string description, BreakdownSeverity severity);
}
