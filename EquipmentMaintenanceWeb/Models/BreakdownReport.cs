using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>
/// Phiếu báo hỏng (D6), do nhân viên vận hành gửi (UC-03).
/// </summary>
public class BreakdownReport : IEntity, IValidatable
{
    public const int MaxDescriptionLength = 500;

    /// <summary>
    /// Constructor tạo mới: thời điểm báo không được ở tương lai so với now (truyền vào).
    /// </summary>
    public BreakdownReport(string id, string equipmentId, string reportedBy, DateTime reportedAt,
        string description, BreakdownSeverity severity, DateTime now)
        : this(id, equipmentId, reportedBy, reportedAt, description, severity)
    {
        if (reportedAt > now)
        {
            throw new DomainValidationException("Thời điểm báo hỏng không được ở tương lai.");
        }
    }

    /// <summary>
    /// Constructor đọc JSON: nhận đủ thuộc tính đã lưu.
    /// </summary>
    [JsonConstructor]
    internal BreakdownReport(string id, string equipmentId, string reportedBy, DateTime reportedAt,
        string description, BreakdownSeverity severity)
    {
        Id = id;
        EquipmentId = equipmentId;
        ReportedBy = reportedBy;
        ReportedAt = reportedAt;
        Description = description;
        Severity = severity;
        Validate();
    }

    public string Id { get; private set; }

    public string EquipmentId { get; private set; }

    /// <summary>Tên người báo.</summary>
    public string ReportedBy { get; private set; }

    public DateTime ReportedAt { get; private set; }

    public string Description { get; private set; }

    public BreakdownSeverity Severity { get; private set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id))
        {
            throw new DomainValidationException("Mã phiếu báo hỏng không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(EquipmentId))
        {
            throw new DomainValidationException("Phiếu báo hỏng phải gắn với một thiết bị.");
        }

        if (string.IsNullOrWhiteSpace(ReportedBy))
        {
            throw new DomainValidationException("Phải ghi tên người báo hỏng.");
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            throw new DomainValidationException("Mô tả hỏng hóc không được để trống.");
        }

        if (Description.Length > MaxDescriptionLength)
        {
            throw new DomainValidationException($"Mô tả hỏng hóc không được quá {MaxDescriptionLength} ký tự.");
        }

        if (!Enum.IsDefined(Severity))
        {
            throw new DomainValidationException("Mức độ hỏng không hợp lệ.");
        }
    }
}
