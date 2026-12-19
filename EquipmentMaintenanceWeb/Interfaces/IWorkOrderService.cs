using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// Một dòng phụ tùng kỹ thuật viên khai khi hoàn thành lệnh (chưa gộp).
/// </summary>
public record UsedPartRequest(string SparePartId, int Quantity);

/// <summary>
/// F1.3.2 – F1.3.4 (UC-04, UC-05): giao, bắt đầu, hoàn thành, hủy lệnh công việc.
/// </summary>
public interface IWorkOrderService
{
    IReadOnlyList<WorkOrder> GetAll();

    /// <summary>Không tìm thấy → DomainValidationException.</summary>
    WorkOrder GetById(string id);

    IReadOnlyList<WorkOrder> GetByTechnician(string technicianId);

    /// <summary>UC-04: QT-02, QT-04.</summary>
    void AssignTechnician(string workOrderId, string technicianId);

    /// <summary>QT-02; sai kỹ thuật viên → WorkOrderAccessDeniedException.</summary>
    void StartWorkOrder(string workOrderId, string technicianId);

    /// <summary>UC-05: QT-02, QT-03, QT-05, QT-07; sai kỹ thuật viên → WorkOrderAccessDeniedException.</summary>
    void CompleteWorkOrder(string workOrderId, string technicianId, IReadOnlyList<UsedPartRequest> usedParts);

    /// <summary>QT-02, QT-07 (khi là lệnh sửa chữa).</summary>
    void CancelWorkOrder(string workOrderId);
}
