namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// Một dòng thống kê thiết bị hỏng nhiều (F1.5.1).
/// </summary>
public record MostFailedEquipmentItem(string EquipmentId, string EquipmentName, int BreakdownCount);

/// <summary>
/// Chi phí phụ tùng của một tháng (F1.5.2).
/// </summary>
public record MonthlySparePartCostItem(int Month, decimal TotalCost);

/// <summary>
/// F1.5.x (UC-07): báo cáo thống kê.
/// </summary>
public interface IReportService
{
    IReadOnlyList<MostFailedEquipmentItem> GetMostFailedEquipment(DateOnly from, DateOnly to, int top);

    IReadOnlyList<MonthlySparePartCostItem> GetMonthlySparePartCost(int year);
}
