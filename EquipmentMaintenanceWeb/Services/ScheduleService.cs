using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Options;
using EquipmentMaintenanceWeb.Services.Factories;
using Microsoft.Extensions.Options;

namespace EquipmentMaintenanceWeb.Services;

/// <summary>F1.2.x (UC-02): lịch bảo trì.</summary>
public class ScheduleService : IScheduleService
{
    private readonly IRepository<MaintenanceSchedule> _schedules;
    private readonly IRepository<EquipmentAsset> _equipments;
    private readonly IRepository<WorkOrder> _workOrders;
    private readonly IEnumerable<IScheduleCalculationStrategy> _strategies;
    private readonly MaintenanceOptions _options;

    public ScheduleService(
        IRepository<MaintenanceSchedule> schedules,
        IRepository<EquipmentAsset> equipments,
        IRepository<WorkOrder> workOrders,
        IEnumerable<IScheduleCalculationStrategy> strategies,
        IOptions<MaintenanceOptions> options)
    {
        _schedules = schedules;
        _equipments = equipments;
        _workOrders = workOrders;
        _strategies = strategies;
        _options = options.Value;
    }

    public IReadOnlyList<MaintenanceSchedule> GetAll() => _schedules.GetAll();

    public MaintenanceSchedule GetById(string id)
        => _schedules.GetById(id) ?? throw new DomainValidationException($"Không tìm thấy lịch bảo trì {id}.");

    /// <summary>UC-02: QT-01, QT-05.</summary>
    public string CreateSchedule(string equipmentId, ScheduleCycleType cycleType, int cycleValue)
    {
        var equipment = GetEquipment(equipmentId);
        equipment.EnsureMaintainable();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var strategy = _strategies.Single(s => s.CycleType == cycleType);
        var nextDueDate = strategy.CalculateNextDueDate(today, cycleValue, equipment);

        var schedule = new MaintenanceSchedule(
            IdGenerator.NextId(_schedules.GetAll(), "MS", 2), equipmentId, cycleType, cycleValue, nextDueDate);
        _schedules.Add(schedule);
        return schedule.Id;
    }

    /// <summary>F1.2.2: lịch đến hạn.</summary>
    public IReadOnlyList<MaintenanceSchedule> GetDueSchedules(DateOnly today)
        => _schedules.GetAll()
            .Where(s => s.IsDue(today, _options.DueSoonDays))
            .OrderBy(s => s.NextDueDate)
            .ToList();

    /// <summary>F1.2.3: mỗi lịch chỉ có một lệnh chưa xong.</summary>
    public string GeneratePreventiveWorkOrder(string scheduleId)
    {
        var schedule = GetById(scheduleId);
        var equipment = GetEquipment(schedule.EquipmentId);

        var workOrders = _workOrders.GetAll();
        var hasUnfinishedOrder = workOrders.OfType<PreventiveWorkOrder>().Any(w => w.ScheduleId == scheduleId
            && w.Status is WorkOrderStatus.New or WorkOrderStatus.Assigned or WorkOrderStatus.InProgress);
        if (hasUnfinishedOrder)
        {
            throw new DomainValidationException("Lịch này đã có lệnh bảo trì đang mở");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var workOrder = new PreventiveWorkOrderCreator(schedule)
            .Create(IdGenerator.NextId(workOrders, "WO", 3), equipment, today);
        _workOrders.Add(workOrder);
        return workOrder.Id;
    }

    private EquipmentAsset GetEquipment(string equipmentId)
        => _equipments.GetById(equipmentId)
            ?? throw new DomainValidationException($"Không tìm thấy thiết bị {equipmentId}.");
}
