using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services;

/// <summary>F1.5.x (UC-07): báo cáo thống kê.</summary>
public class ReportService : IReportService
{
    private readonly IRepository<BreakdownReport> _reports;
    private readonly IRepository<EquipmentAsset> _equipments;
    private readonly IRepository<WorkOrder> _workOrders;

    public ReportService(
        IRepository<BreakdownReport> reports,
        IRepository<EquipmentAsset> equipments,
        IRepository<WorkOrder> workOrders)
    {
        _reports = reports;
        _equipments = equipments;
        _workOrders = workOrders;
    }

    /// <summary>F1.5.1: thiết bị hỏng nhiều nhất.</summary>
    public IReadOnlyList<MostFailedEquipmentItem> GetMostFailedEquipment(DateOnly from, DateOnly to, int top)
    {
        var names = _equipments.GetAll().ToDictionary(e => e.Id, e => e.Name);

        return _reports.GetAll()
            .Where(r => DateOnly.FromDateTime(r.ReportedAt) >= from && DateOnly.FromDateTime(r.ReportedAt) <= to)
            .GroupBy(r => r.EquipmentId)
            .Select(g => new MostFailedEquipmentItem(g.Key, names.GetValueOrDefault(g.Key, g.Key), g.Count()))
            .OrderByDescending(i => i.BreakdownCount)
            .ThenBy(i => i.EquipmentId, StringComparer.Ordinal)
            .Take(top)
            .ToList();
    }

    /// <summary>F1.5.2: chi phí phụ tùng theo tháng.</summary>
    public IReadOnlyList<MonthlySparePartCostItem> GetMonthlySparePartCost(int year)
        => _workOrders.GetAll()
            .Where(w => w.Status == WorkOrderStatus.Completed && w.CompletedDate?.Year == year)
            .GroupBy(w => w.CompletedDate!.Value.Month)
            .Select(g => new MonthlySparePartCostItem(g.Key, g.Sum(w => w.GetTotalPartsCost())))
            .OrderBy(i => i.Month)
            .ToList();
}
