using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services.Factories;

/// <summary>Factory Method: lớp tạo lệnh chung.</summary>
public abstract class WorkOrderCreator
{
    /// <summary>QT-01: chặn thiết bị đã thanh lý.</summary>
    public WorkOrder Create(string newId, EquipmentAsset equipment, DateOnly today)
    {
        equipment.EnsureMaintainable();
        WorkOrder order = CreateWorkOrder(newId, equipment.Id, today);
        order.Validate();
        return order;
    }

    /// <summary>Lớp con quyết định loại lệnh.</summary>
    protected abstract WorkOrder CreateWorkOrder(string newId, string equipmentId, DateOnly today);
}
