using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services.Factories;

/// <summary>Tạo lệnh bảo trì định kỳ (F1.2.3).</summary>
public class PreventiveWorkOrderCreator : WorkOrderCreator
{
    private readonly MaintenanceSchedule _schedule;

    public PreventiveWorkOrderCreator(MaintenanceSchedule schedule)
    {
        _schedule = schedule;
    }

    /// <summary>Hạn không trước hôm nay.</summary>
    protected override WorkOrder CreateWorkOrder(string newId, string equipmentId, DateOnly today)
    {
        var dueDate = _schedule.NextDueDate < today ? today : _schedule.NextDueDate;
        return new PreventiveWorkOrder(newId, equipmentId, today, dueDate, _schedule.Id);
    }
}
