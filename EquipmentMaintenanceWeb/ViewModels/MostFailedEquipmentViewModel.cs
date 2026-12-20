using System.ComponentModel.DataAnnotations;
using EquipmentMaintenanceWeb.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Báo cáo thiết bị hỏng nhiều (F1.5.1).</summary>
public class MostFailedEquipmentViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Hãy nhập ngày bắt đầu.")]
    [Display(Name = "Từ ngày")]
    public DateOnly From { get; set; } = new(DateTime.Today.Year, 1, 1);

    [Required(ErrorMessage = "Hãy nhập ngày kết thúc.")]
    [Display(Name = "Đến ngày")]
    public DateOnly To { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "Hãy nhập số thiết bị.")]
    [Range(1, 100, ErrorMessage = "Số thiết bị từ 1 đến 100.")]
    [Display(Name = "Số thiết bị")]
    public int Top { get; set; } = 5;

    [BindNever]
    public IReadOnlyList<MostFailedEquipmentItem> Items { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (From > To)
        {
            yield return new ValidationResult("Ngày bắt đầu không được sau ngày kết thúc.", [nameof(From)]);
        }
    }
}
