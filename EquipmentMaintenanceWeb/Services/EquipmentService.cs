using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services;

/// <summary>F1.1.1 (UC-01): thêm, sửa, thanh lý thiết bị (D1).</summary>
public class EquipmentService : IEquipmentService
{
    private readonly IRepository<EquipmentAsset> _equipments;
    private readonly IRepository<WorkOrder> _workOrders;

    public EquipmentService(IRepository<EquipmentAsset> equipments, IRepository<WorkOrder> workOrders)
    {
        _equipments = equipments;
        _workOrders = workOrders;
    }

    public IReadOnlyList<EquipmentAsset> GetAll() => _equipments.GetAll();

    public EquipmentAsset GetById(string id)
        => _equipments.GetById(id) ?? throw new DomainValidationException($"Không tìm thấy thiết bị {id}.");

    public void CreateElectrical(string id, string name, string locationId, string supplierId, DateOnly installedDate,
                                 int operatingHours, double averageDailyHours, double powerRatingKw, int voltageV)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        _equipments.Add(new ElectricalEquipment(id, name, locationId, supplierId, installedDate,
            operatingHours, averageDailyHours, powerRatingKw, voltageV, today));
    }

    public void CreateMechanical(string id, string name, string locationId, string supplierId, DateOnly installedDate,
                                 int operatingHours, double averageDailyHours, double loadCapacityKg)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        _equipments.Add(new MechanicalEquipment(id, name, locationId, supplierId, installedDate,
            operatingHours, averageDailyHours, loadCapacityKg, today));
    }

    public void Update(string id, string name, string locationId, string supplierId, int operatingHours, double averageDailyHours)
    {
        var equipment = GetById(id);
        equipment.UpdateDetails(name, locationId, supplierId, averageDailyHours);
        equipment.UpdateOperatingHours(operatingHours);
        _equipments.Update(equipment);
    }

    /// <summary>Chặn thanh lý khi còn lệnh chưa xong.</summary>
    public void Decommission(string id)
    {
        var equipment = GetById(id);

        var hasUnfinishedOrder = _workOrders.GetAll().Any(w => w.EquipmentId == id
            && w.Status is WorkOrderStatus.New or WorkOrderStatus.Assigned or WorkOrderStatus.InProgress);
        if (hasUnfinishedOrder)
        {
            throw new InvalidEquipmentException(
                "Thiết bị còn lệnh công việc chưa xong, hãy hoàn thành hoặc hủy trước khi thanh lý");
        }

        equipment.Decommission();
        _equipments.Update(equipment);
    }
}
