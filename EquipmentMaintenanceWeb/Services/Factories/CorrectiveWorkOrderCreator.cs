using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services.Factories;

/// <summary>Tạo lệnh sửa chữa (QT-06).</summary>
public class CorrectiveWorkOrderCreator : WorkOrderCreator
{
    private readonly BreakdownReport _report;

    public CorrectiveWorkOrderCreator(BreakdownReport report)
    {
        _report = report;
    }

    /// <summary>Hạn theo mức độ hỏng.</summary>
    protected override WorkOrder CreateWorkOrder(string newId, string equipmentId, DateOnly today)
        => new CorrectiveWorkOrder(newId, equipmentId, today, today.AddDays(GetDueDays(_report.Severity)), _report.Id);

    private static int GetDueDays(BreakdownSeverity severity) => severity switch
    {
        BreakdownSeverity.Critical => 1,
        BreakdownSeverity.High => 2,
        BreakdownSeverity.Medium => 3,
        BreakdownSeverity.Low => 7,
        _ => throw new DomainValidationException("Mức độ hỏng không hợp lệ.")
    };
}
