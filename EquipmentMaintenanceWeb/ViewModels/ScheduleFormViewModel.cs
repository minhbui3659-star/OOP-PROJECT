using System.ComponentModel.DataAnnotations;
using EquipmentMaintenanceWeb.Enums;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form lập lịch bảo trì (UC-02).</summary>
public class ScheduleFormViewModel : IValidatableObject
{
    private const int MaxDays = 3650;
    private const int MaxMonths = 120;

    [Required(ErrorMessage = "Hãy chọn thiết bị.")]
    [Display(Name = "Thiết bị")]
    public string EquipmentId { get; set; } = "";

    [Required(ErrorMessage = "Hãy chọn kiểu chu kỳ.")]
    [Display(Name = "Kiểu chu kỳ")]
    public ScheduleCycleType CycleType { get; set; }

    [Required(ErrorMessage = "Hãy nhập giá trị chu kỳ.")]
    [Range(1, 100000, ErrorMessage = "Chu kỳ từ 1 đến 100.000.")]
    [Display(Name = "Giá trị chu kỳ")]
    public int CycleValue { get; set; } = 30;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CycleType == ScheduleCycleType.ByDays && CycleValue > MaxDays)
        {
            yield return new ValidationResult("Chu kỳ theo ngày tối đa 3650 ngày.", [nameof(CycleValue)]);
        }

        if (CycleType == ScheduleCycleType.ByCalendarMonths && CycleValue > MaxMonths)
        {
            yield return new ValidationResult("Chu kỳ theo tháng tối đa 120 tháng.", [nameof(CycleValue)]);
        }
    }
}
