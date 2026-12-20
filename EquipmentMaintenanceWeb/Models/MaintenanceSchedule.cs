using System.Text.Json.Serialization;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;

namespace EquipmentMaintenanceWeb.Models;

/// <summary>Lịch bảo trì (D2), Context của Strategy.</summary>
public class MaintenanceSchedule : IEntity, IValidatable
{
    /// <summary>Tạo mới và đọc từ JSON.</summary>
    [JsonConstructor]
    public MaintenanceSchedule(string id, string equipmentId, ScheduleCycleType cycleType, int cycleValue, DateOnly nextDueDate)
    {
        Id = id;
        EquipmentId = equipmentId;
        CycleType = cycleType;
        CycleValue = cycleValue;
        NextDueDate = nextDueDate;
        Validate();
    }

    public string Id { get; private set; }

    public string EquipmentId { get; private set; }

    public ScheduleCycleType CycleType { get; private set; }

    /// <summary>Số ngày hoặc số giờ.</summary>
    public int CycleValue { get; private set; }

    public DateOnly NextDueDate { get; private set; }

    /// <summary>QT-05: tính lại NextDueDate.</summary>
    public void UpdateNextDueDate(IScheduleCalculationStrategy strategy, DateOnly completedDate, EquipmentAsset equipment)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        ArgumentNullException.ThrowIfNull(equipment);

        if (strategy.CycleType != CycleType)
        {
            throw new DomainValidationException(
                $"Cách tính {strategy.CycleType} không khớp kiểu chu kỳ {CycleType} của lịch {Id}.");
        }

        if (equipment.Id != EquipmentId)
        {
            throw new DomainValidationException($"Thiết bị {equipment.Id} không thuộc lịch {Id}.");
        }

        var nextDueDate = strategy.CalculateNextDueDate(completedDate, CycleValue, equipment);

        if (nextDueDate < completedDate)
        {
            throw new DomainValidationException("Ngày bảo trì kế tiếp không được trước ngày hoàn thành lệnh.");
        }

        NextDueDate = nextDueDate;
    }

    /// <summary>F1.2.2: lịch đến hạn.</summary>
    public bool IsDue(DateOnly today, int daysAhead) => NextDueDate <= today.AddDays(daysAhead);

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id))
        {
            throw new DomainValidationException("Mã lịch bảo trì không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(EquipmentId))
        {
            throw new DomainValidationException("Lịch bảo trì phải gắn với một thiết bị.");
        }

        if (CycleValue <= 0)
        {
            throw new DomainValidationException("Giá trị chu kỳ phải lớn hơn 0.");
        }

        if (!Enum.IsDefined(CycleType))
        {
            throw new DomainValidationException("Kiểu chu kỳ bảo trì không hợp lệ.");
        }
    }
}
