using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Options;
using Microsoft.Extensions.Options;

namespace EquipmentMaintenanceWeb.Services;

/// <summary>F1.3.2 – F1.3.4 (UC-04, UC-05): lệnh công việc.</summary>
public class WorkOrderService : IWorkOrderService
{
    private readonly IRepository<WorkOrder> _workOrders;
    private readonly IRepository<SparePart> _spareParts;
    private readonly IRepository<Technician> _technicians;
    private readonly IRepository<MaintenanceSchedule> _schedules;
    private readonly IRepository<EquipmentAsset> _equipments;
    private readonly IEnumerable<IScheduleCalculationStrategy> _strategies;
    private readonly MaintenanceOptions _options;

    public WorkOrderService(
        IRepository<WorkOrder> workOrders,
        IRepository<SparePart> spareParts,
        IRepository<Technician> technicians,
        IRepository<MaintenanceSchedule> schedules,
        IRepository<EquipmentAsset> equipments,
        IEnumerable<IScheduleCalculationStrategy> strategies,
        IOptions<MaintenanceOptions> options)
    {
        _workOrders = workOrders;
        _spareParts = spareParts;
        _technicians = technicians;
        _schedules = schedules;
        _equipments = equipments;
        _strategies = strategies;
        _options = options.Value;
    }

    public IReadOnlyList<WorkOrder> GetAll() => _workOrders.GetAll();

    public WorkOrder GetById(string id)
        => _workOrders.GetById(id) ?? throw new DomainValidationException($"Không tìm thấy lệnh công việc {id}.");

    public IReadOnlyList<WorkOrder> GetByTechnician(string technicianId)
        => _workOrders.GetAll().Where(w => w.TechnicianId == technicianId).ToList();

    /// <summary>UC-04: QT-02, QT-04.</summary>
    public void AssignTechnician(string workOrderId, string technicianId)
    {
        var workOrder = GetById(workOrderId);
        var technician = _technicians.GetById(technicianId)
            ?? throw new DomainValidationException($"Không tìm thấy kỹ thuật viên {technicianId}.");

        var openCount = _workOrders.GetAll().Count(w => w.TechnicianId == technicianId && w.IsOpen);
        if (openCount >= _options.MaxOpenWorkOrdersPerTechnician)
        {
            throw new TechnicianWorkloadExceededException(
                $"Kỹ thuật viên {technician.FullName} đang giữ {openCount} lệnh mở, tối đa {_options.MaxOpenWorkOrdersPerTechnician} lệnh.");
        }

        workOrder.Assign(technicianId);
        _workOrders.Update(workOrder);
    }

    /// <summary>F1.3.3: QT-02.</summary>
    public void StartWorkOrder(string workOrderId, string technicianId)
    {
        var workOrder = GetById(workOrderId);
        EnsureAssignedTo(workOrder, technicianId);

        workOrder.Start();
        _workOrders.Update(workOrder);
    }

    /// <summary>UC-05: QT-02, QT-03, QT-05, QT-07.</summary>
    public void CompleteWorkOrder(string workOrderId, string technicianId, IReadOnlyList<UsedPartRequest> usedParts)
    {
        var workOrder = GetById(workOrderId);
        EnsureAssignedTo(workOrder, technicianId);

        if (workOrder.Status != WorkOrderStatus.InProgress)
        {
            throw new InvalidStateTransitionException(
                $"Chỉ hoàn thành được lệnh đang thực hiện (lệnh {workOrder.Id} đang ở trạng thái {workOrder.Status}).");
        }

        // QT-03: kiểm tra đủ hàng trước khi trừ.
        var partsToIssue = MergeAndCheckStock(usedParts);

        foreach (var (part, quantity) in partsToIssue)
        {
            part.DeductStock(quantity);
            workOrder.AddUsedPart(new SparePartUsage(part.Id, quantity, part.UnitPrice));
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        workOrder.Complete(today);

        var equipment = GetEquipment(workOrder.EquipmentId);
        switch (workOrder)
        {
            case PreventiveWorkOrder preventive:
                // QT-05
                var schedule = _schedules.GetById(preventive.ScheduleId)
                    ?? throw new DomainValidationException($"Không tìm thấy lịch bảo trì {preventive.ScheduleId}.");
                var strategy = _strategies.Single(s => s.CycleType == schedule.CycleType);
                schedule.UpdateNextDueDate(strategy, today, equipment);
                _schedules.Update(schedule);
                break;

            case CorrectiveWorkOrder:
                // QT-07
                equipment.MarkAsActive();
                _equipments.Update(equipment);
                break;
        }

        foreach (var (part, _) in partsToIssue)
        {
            _spareParts.Update(part);
        }

        _workOrders.Update(workOrder);
    }

    /// <summary>F1.3.3: QT-02, QT-07.</summary>
    public void CancelWorkOrder(string workOrderId)
    {
        var workOrder = GetById(workOrderId);
        workOrder.Cancel();

        if (workOrder is CorrectiveWorkOrder)
        {
            var equipment = GetEquipment(workOrder.EquipmentId);
            equipment.MarkAsActive();
            _equipments.Update(equipment);
        }

        _workOrders.Update(workOrder);
    }

    /// <summary>QT-03: gộp theo mã rồi kiểm tra tồn kho.</summary>
    private List<(SparePart Part, int Quantity)> MergeAndCheckStock(IReadOnlyList<UsedPartRequest> usedParts)
    {
        if (usedParts.Any(r => r.Quantity <= 0))
        {
            throw new DomainValidationException("Số lượng phụ tùng phải lớn hơn 0.");
        }

        var result = new List<(SparePart Part, int Quantity)>();
        foreach (var group in usedParts.GroupBy(r => r.SparePartId))
        {
            var part = _spareParts.GetById(group.Key)
                ?? throw new DomainValidationException($"Không tìm thấy phụ tùng {group.Key}.");

            // Dùng long để không tràn số.
            var total = group.Sum(r => (long)r.Quantity);
            if (total > int.MaxValue || !part.HasEnoughStock((int)total))
            {
                throw new InsufficientSparePartException(
                    $"Phụ tùng {part.Name} chỉ còn {part.StockQuantity}, không đủ {total}");
            }

            result.Add((part, (int)total));
        }

        return result;
    }

    /// <summary>Chỉ kỹ thuật viên được giao mới thao tác.</summary>
    private static void EnsureAssignedTo(WorkOrder workOrder, string technicianId)
    {
        if (workOrder.TechnicianId != technicianId)
        {
            throw new WorkOrderAccessDeniedException($"Lệnh {workOrder.Id} không được giao cho bạn.");
        }
    }

    private EquipmentAsset GetEquipment(string equipmentId)
        => _equipments.GetById(equipmentId)
            ?? throw new DomainValidationException($"Không tìm thấy thiết bị {equipmentId}.");
}
