using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenance.Tests.Fakes;

/// <summary>Tạo đối tượng mẫu cho test.</summary>
public static class TestData
{
    public static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    public static EquipmentAsset Equipment(
        string id = "EQ-01", EquipmentStatus status = EquipmentStatus.Active, double averageDailyHours = 8)
    {
        var equipment = new ElectricalEquipment(
            id, "Máy nén khí", "LOC-01", "SUP-01", Today.AddYears(-1), 1000, averageDailyHours, 22, 380, Today);

        if (status == EquipmentStatus.Broken)
        {
            equipment.MarkAsBroken();
        }
        else if (status == EquipmentStatus.Decommissioned)
        {
            equipment.Decommission();
        }

        return equipment;
    }

    public static WorkOrder Corrective(
        string id = "WO-001", WorkOrderStatus status = WorkOrderStatus.New, string technicianId = "Tech-01")
        => MoveTo(new CorrectiveWorkOrder(id, "EQ-01", Today, Today.AddDays(2), "BR-001"), status, technicianId);

    public static WorkOrder Preventive(
        string id = "WO-001", WorkOrderStatus status = WorkOrderStatus.New, string technicianId = "Tech-01")
        => MoveTo(new PreventiveWorkOrder(id, "EQ-01", Today, Today.AddDays(2), "MS-01"), status, technicianId);

    public static MaintenanceSchedule Schedule(
        ScheduleCycleType cycleType = ScheduleCycleType.ByDays, int cycleValue = 90, DateOnly? nextDueDate = null)
        => new("MS-01", "EQ-01", cycleType, cycleValue, nextDueDate ?? Today);

    public static SparePart Part(string id = "SP-07", int stock = 3)
        => new(id, $"Phụ tùng {id}", 85000m, stock, 5, "SUP-02");

    public static BreakdownReport Report(BreakdownSeverity severity)
    {
        var now = DateTime.Now;
        return new BreakdownReport("BR-001", "EQ-01", "Tài", now, "Máy kêu to", severity, now);
    }

    /// <summary>Đưa lệnh tới trạng thái cần thử bằng các bước hợp lệ.</summary>
    private static WorkOrder MoveTo(WorkOrder order, WorkOrderStatus status, string technicianId)
    {
        if (status is WorkOrderStatus.Assigned or WorkOrderStatus.InProgress or WorkOrderStatus.Completed)
        {
            order.Assign(technicianId);
        }

        if (status is WorkOrderStatus.InProgress or WorkOrderStatus.Completed)
        {
            order.Start();
        }

        if (status == WorkOrderStatus.Completed)
        {
            order.Complete(Today);
        }

        if (status == WorkOrderStatus.Cancelled)
        {
            order.Cancel();
        }

        return order;
    }
}
