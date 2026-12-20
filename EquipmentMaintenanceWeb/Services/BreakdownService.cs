using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Services.Factories;

namespace EquipmentMaintenanceWeb.Services;

/// <summary>F1.3.1 (UC-03): báo hỏng thiết bị (D6).</summary>
public class BreakdownService : IBreakdownService
{
    private readonly IRepository<BreakdownReport> _reports;
    private readonly IRepository<EquipmentAsset> _equipments;
    private readonly IRepository<WorkOrder> _workOrders;

    public BreakdownService(
        IRepository<BreakdownReport> reports,
        IRepository<EquipmentAsset> equipments,
        IRepository<WorkOrder> workOrders)
    {
        _reports = reports;
        _equipments = equipments;
        _workOrders = workOrders;
    }

    public IReadOnlyList<BreakdownReport> GetAll() => _reports.GetAll();

    public BreakdownReport GetById(string id)
        => _reports.GetById(id) ?? throw new DomainValidationException($"Không tìm thấy phiếu báo hỏng {id}.");

    public string? GetWorkOrderIdForReport(string breakdownReportId)
        => _workOrders.GetAll().OfType<CorrectiveWorkOrder>()
            .FirstOrDefault(w => w.BreakdownReportId == breakdownReportId)?.Id;

    /// <summary>UC-03: QT-01, QT-08, QT-06.</summary>
    public BreakdownSubmissionResult SubmitBreakdownReport(string equipmentId, string reportedBy,
                                                           string description, BreakdownSeverity severity)
    {
        var equipment = _equipments.GetById(equipmentId)
            ?? throw new DomainValidationException($"Không tìm thấy thiết bị {equipmentId}.");
        equipment.EnsureMaintainable();
        equipment.EnsureCanReportBreakdown();

        var now = DateTime.Now;
        var report = new BreakdownReport(
            IdGenerator.NextId(_reports.GetAll(), "BR", 3), equipmentId, reportedBy, now, description, severity, now);

        equipment.MarkAsBroken();

        var workOrder = new CorrectiveWorkOrderCreator(report)
            .Create(IdGenerator.NextId(_workOrders.GetAll(), "WO", 3), equipment, DateOnly.FromDateTime(now));

        _reports.Add(report);
        _equipments.Update(equipment);
        _workOrders.Add(workOrder);

        return new BreakdownSubmissionResult(report.Id, workOrder.Id);
    }
}
