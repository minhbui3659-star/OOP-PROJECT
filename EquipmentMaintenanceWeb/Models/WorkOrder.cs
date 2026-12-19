using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Lệnh công việc (D3). Lớp trừu tượng, có 2 lớp con: PreventiveWorkOrder, CorrectiveWorkOrder.
/// Chứa các dòng phụ tùng đã xuất (Composition).
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(PreventiveWorkOrder), "Preventive")]
[JsonDerivedType(typeof(CorrectiveWorkOrder), "Corrective")]
public abstract class WorkOrder : IEntity, IValidatable
{
    /// <summary>
    /// QT-02: bảng chuyển trạng thái hợp lệ.
    /// </summary>
    private static readonly IReadOnlyDictionary<WorkOrderStatus, WorkOrderStatus[]> AllowedTransitions =
        new Dictionary<WorkOrderStatus, WorkOrderStatus[]>
        {
            [WorkOrderStatus.New] = [WorkOrderStatus.Assigned, WorkOrderStatus.Cancelled],
            [WorkOrderStatus.Assigned] = [WorkOrderStatus.InProgress, WorkOrderStatus.Cancelled],
            [WorkOrderStatus.InProgress] = [WorkOrderStatus.Completed],
            [WorkOrderStatus.Completed] = [],
            [WorkOrderStatus.Cancelled] = []
        };

    private readonly List<SparePartUsage> _usedParts = new();

    /// <summary>
    /// Chỉ gán thuộc tính chung, KHÔNG gọi Validate(): lớp con gọi Validate() ở dòng cuối
    /// constructor của mình, sau khi đã gán xong thuộc tính riêng.
    /// </summary>
    protected WorkOrder(string id, string equipmentId, string? technicianId, DateOnly createdDate,
        DateOnly dueDate, DateOnly? completedDate, WorkOrderStatus status,
        IReadOnlyCollection<SparePartUsage>? usedParts)
    {
        Id = id;
        EquipmentId = equipmentId;
        TechnicianId = technicianId;
        CreatedDate = createdDate;
        DueDate = dueDate;
        CompletedDate = completedDate;
        Status = status;

        if (usedParts != null)
        {
            _usedParts.AddRange(usedParts);
        }
    }

    public string Id { get; private set; }

    public string EquipmentId { get; private set; }

    public string? TechnicianId { get; private set; }

    public DateOnly CreatedDate { get; private set; }

    public DateOnly DueDate { get; private set; }

    public DateOnly? CompletedDate { get; private set; }

    public WorkOrderStatus Status { get; private set; }

    /// <summary>Các dòng phụ tùng, chỉ đọc từ bên ngoài.</summary>
    public IReadOnlyCollection<SparePartUsage> UsedParts => _usedParts.AsReadOnly();

    /// <summary>Lệnh đang mở (Assigned hoặc InProgress), dùng cho QT-04. Tính ra, không lưu.</summary>
    [JsonIgnore]
    public bool IsOpen => Status is WorkOrderStatus.Assigned or WorkOrderStatus.InProgress;

    /// <summary>
    /// QT-02: chỉ chuyển trạng thái theo AllowedTransitions.
    /// </summary>
    private void TransitionTo(WorkOrderStatus newStatus)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(newStatus))
        {
            throw new InvalidStateTransitionException($"Không thể chuyển lệnh từ {Status} sang {newStatus}.");
        }

        Status = newStatus;
    }

    /// <summary>
    /// QT-02: New → Assigned, gán kỹ thuật viên. (QT-04 do WorkOrderService kiểm tra.)
    /// </summary>
    public void Assign(string technicianId)
    {
        if (string.IsNullOrWhiteSpace(technicianId))
        {
            throw new DomainValidationException("Phải chọn kỹ thuật viên để giao lệnh.");
        }

        TransitionTo(WorkOrderStatus.Assigned);
        TechnicianId = technicianId;
    }

    /// <summary>
    /// QT-02: Assigned → InProgress.
    /// </summary>
    public void Start()
    {
        TransitionTo(WorkOrderStatus.InProgress);
    }

    /// <summary>
    /// QT-02: InProgress → Completed, gán ngày hoàn thành.
    /// </summary>
    public void Complete(DateOnly completedDate)
    {
        if (completedDate < CreatedDate)
        {
            throw new DomainValidationException("Ngày hoàn thành không được trước ngày lập lệnh.");
        }

        TransitionTo(WorkOrderStatus.Completed);
        CompletedDate = completedDate;
    }

    /// <summary>
    /// QT-02: New/Assigned → Cancelled. Giữ nguyên TechnicianId lúc hủy.
    /// </summary>
    public void Cancel()
    {
        TransitionTo(WorkOrderStatus.Cancelled);
    }

    /// <summary>
    /// Bất biến (5): chỉ thêm dòng phụ tùng khi lệnh đang thực hiện; mỗi SparePartId đúng một dòng.
    /// </summary>
    public void AddUsedPart(SparePartUsage usage)
    {
        ArgumentNullException.ThrowIfNull(usage);

        if (Status != WorkOrderStatus.InProgress)
        {
            throw new InvalidStateTransitionException(
                $"Chỉ ghi phụ tùng khi lệnh đang thực hiện (lệnh {Id} đang ở trạng thái {Status}).");
        }

        if (_usedParts.Any(p => p.SparePartId == usage.SparePartId))
        {
            throw new DomainValidationException($"Phụ tùng {usage.SparePartId} đã có trên lệnh {Id}.");
        }

        _usedParts.Add(usage);
    }

    /// <summary>
    /// Tổng tiền phụ tùng của lệnh (F1.5.2).
    /// </summary>
    public decimal GetTotalPartsCost() => _usedParts.Sum(p => p.LineTotal);

    /// <summary>Nguồn lệnh, hiển thị cột "Nguồn lệnh".</summary>
    public abstract string GetSourceReference();

    /// <summary>Tên loại lệnh tiếng Việt.</summary>
    public abstract string GetOrderTypeName();

    /// <summary>
    /// Kiểm tra 5 bất biến của lệnh công việc.
    /// </summary>
    public virtual void Validate()
    {
        // (1) Id, EquipmentId không rỗng.
        if (string.IsNullOrWhiteSpace(Id))
        {
            throw new DomainValidationException("Số lệnh không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(EquipmentId))
        {
            throw new DomainValidationException("Lệnh công việc phải gắn với một thiết bị.");
        }

        if (!Enum.IsDefined(Status))
        {
            throw new DomainValidationException("Trạng thái lệnh công việc không hợp lệ.");
        }

        // (2) DueDate ≥ CreatedDate.
        if (DueDate < CreatedDate)
        {
            throw new DomainValidationException("Hạn hoàn thành không được trước ngày lập lệnh.");
        }

        // (3) TechnicianId theo trạng thái (Cancelled giữ nguyên giá trị lúc hủy).
        if (Status == WorkOrderStatus.New && TechnicianId != null)
        {
            throw new DomainValidationException("Lệnh mới chưa được có kỹ thuật viên.");
        }

        if (Status is (WorkOrderStatus.Assigned or WorkOrderStatus.InProgress or WorkOrderStatus.Completed)
            && string.IsNullOrWhiteSpace(TechnicianId))
        {
            throw new DomainValidationException($"Lệnh ở trạng thái {Status} phải có kỹ thuật viên.");
        }

        // (4) CompletedDate != null khi và chỉ khi Status == Completed.
        if ((CompletedDate != null) != (Status == WorkOrderStatus.Completed))
        {
            throw new DomainValidationException("Chỉ lệnh đã hoàn thành mới có ngày hoàn thành.");
        }

        // (5) Dòng phụ tùng chỉ có từ khi lệnh thực hiện; mỗi SparePartId đúng một dòng.
        if (_usedParts.Count > 0 && Status is not (WorkOrderStatus.InProgress or WorkOrderStatus.Completed))
        {
            throw new DomainValidationException($"Lệnh ở trạng thái {Status} không được có dòng phụ tùng.");
        }

        if (_usedParts.Any(p => p == null))
        {
            throw new DomainValidationException("Dòng phụ tùng không hợp lệ.");
        }

        if (_usedParts.Select(p => p.SparePartId).Distinct().Count() != _usedParts.Count)
        {
            throw new DomainValidationException("Mỗi phụ tùng chỉ được có một dòng trên một lệnh.");
        }
    }
}
