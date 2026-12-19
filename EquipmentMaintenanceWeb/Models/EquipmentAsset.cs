using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Thiết bị (D1). Lớp trừu tượng, có 2 lớp con: ElectricalEquipment, MechanicalEquipment.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(ElectricalEquipment), "Electrical")]
[JsonDerivedType(typeof(MechanicalEquipment), "Mechanical")]
public abstract class EquipmentAsset : IEntity, IValidatable
{
    /// <summary>
    /// Chỉ gán thuộc tính chung, KHÔNG gọi Validate(): lớp con gọi Validate() ở dòng cuối
    /// constructor của mình, sau khi đã gán xong thuộc tính riêng.
    /// </summary>
    protected EquipmentAsset(string id, string name, string locationId, string supplierId,
        DateOnly installedDate, EquipmentStatus status, int operatingHours, double averageDailyHours)
    {
        Id = id;
        Name = name;
        LocationId = locationId;
        SupplierId = supplierId;
        InstalledDate = installedDate;
        Status = status;
        OperatingHours = operatingHours;
        AverageDailyHours = averageDailyHours;
    }

    public string Id { get; private set; }

    public string Name { get; private set; }

    public string LocationId { get; private set; }

    public string SupplierId { get; private set; }

    public DateOnly InstalledDate { get; private set; }

    public EquipmentStatus Status { get; private set; }

    public int OperatingHours { get; private set; }

    public double AverageDailyHours { get; private set; }

    /// <summary>
    /// QT-01: thiết bị đã thanh lý không được tạo lệnh mới, không được lập lịch mới.
    /// </summary>
    public void EnsureMaintainable()
    {
        if (Status == EquipmentStatus.Decommissioned)
        {
            throw new InvalidEquipmentException(
                $"Thiết bị {Id} đã thanh lý, không thể lập lịch hay tạo lệnh công việc mới.");
        }
    }

    /// <summary>
    /// QT-08: thiết bị đang hỏng không nhận báo hỏng mới. Luôn gọi sau EnsureMaintainable().
    /// </summary>
    public void EnsureCanReportBreakdown()
    {
        if (Status == EquipmentStatus.Broken)
        {
            throw new InvalidEquipmentException(
                $"Thiết bị {Id} đang hỏng, đã có lệnh sửa chữa, không nhận báo hỏng mới.");
        }
    }

    /// <summary>
    /// QT-06: báo hỏng thì thiết bị chuyển Active → Broken.
    /// </summary>
    public void MarkAsBroken()
    {
        if (Status != EquipmentStatus.Active)
        {
            throw new InvalidEquipmentException(
                $"Chỉ thiết bị đang hoạt động mới chuyển sang hỏng được (thiết bị {Id} đang ở trạng thái {Status}).");
        }

        Status = EquipmentStatus.Broken;
    }

    /// <summary>
    /// QT-07: hoàn thành hoặc hủy lệnh sửa chữa thì thiết bị chuyển Broken → Active. Chỉ nhận từ Broken.
    /// </summary>
    public void MarkAsActive()
    {
        if (Status != EquipmentStatus.Broken)
        {
            throw new InvalidEquipmentException(
                $"Chỉ thiết bị đang hỏng mới chuyển về hoạt động được (thiết bị {Id} đang ở trạng thái {Status}).");
        }

        Status = EquipmentStatus.Active;
    }

    /// <summary>
    /// Thanh lý: Active hoặc Broken → Decommissioned (trạng thái cuối).
    /// Việc chặn thanh lý khi còn lệnh mở do EquipmentService.Decommission làm.
    /// </summary>
    public void Decommission()
    {
        if (Status == EquipmentStatus.Decommissioned)
        {
            throw new InvalidEquipmentException($"Thiết bị {Id} đã thanh lý trước đó.");
        }

        Status = EquipmentStatus.Decommissioned;
    }

    /// <summary>
    /// Sửa thông tin chung (không sửa InstalledDate và thông số riêng của lớp con), rồi kiểm tra bất biến.
    /// </summary>
    public void UpdateDetails(string name, string locationId, string supplierId, double averageDailyHours)
    {
        Name = name;
        LocationId = locationId;
        SupplierId = supplierId;
        AverageDailyHours = averageDailyHours;
        Validate();
    }

    /// <summary>
    /// Cập nhật tổng giờ vận hành: chỉ cho tăng hoặc giữ nguyên.
    /// </summary>
    public void UpdateOperatingHours(int hours)
    {
        if (hours < OperatingHours)
        {
            throw new DomainValidationException(
                $"Giờ vận hành mới ({hours}) không được nhỏ hơn giờ vận hành hiện tại ({OperatingHours}).");
        }

        OperatingHours = hours;
    }

    /// <summary>
    /// Mô tả kỹ thuật ngắn, hiển thị trên danh sách (đa hình).
    /// </summary>
    public abstract string GetTechnicalSummary();

    /// <summary>
    /// Bất biến chung (1), (2), (3), (6). Bất biến (4) kiểm tra riêng ở constructor tạo mới.
    /// </summary>
    public virtual void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id))
        {
            throw new DomainValidationException("Mã thiết bị không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new DomainValidationException("Tên thiết bị không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(LocationId))
        {
            throw new DomainValidationException("Vị trí đặt thiết bị không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(SupplierId))
        {
            throw new DomainValidationException("Nhà cung cấp thiết bị không được để trống.");
        }

        if (OperatingHours < 0)
        {
            throw new DomainValidationException("Giờ vận hành không được âm.");
        }

        if (!(AverageDailyHours > 0 && AverageDailyHours <= 24))
        {
            throw new DomainValidationException("Giờ chạy trung bình mỗi ngày phải lớn hơn 0 và không quá 24.");
        }

        if (!Enum.IsDefined(Status))
        {
            throw new DomainValidationException("Trạng thái thiết bị không hợp lệ.");
        }
    }

    /// <summary>
    /// Bất biến (4): ngày lắp đặt không sau hôm nay. Chỉ gọi ở constructor tạo mới của lớp con.
    /// </summary>
    protected void EnsureInstalledDateNotInFuture(DateOnly today)
    {
        if (InstalledDate > today)
        {
            throw new DomainValidationException("Ngày lắp đặt không được sau ngày hôm nay.");
        }
    }
}
