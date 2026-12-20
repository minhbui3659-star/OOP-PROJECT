using System.ComponentModel.DataAnnotations;
using EquipmentMaintenanceWeb.Enums;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form báo hỏng (UC-03).</summary>
public class ReportBreakdownViewModel
{
    [Required(ErrorMessage = "Hãy chọn thiết bị.")]
    [Display(Name = "Thiết bị")]
    public string EquipmentId { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập người báo.")]
    [StringLength(100, ErrorMessage = "Người báo tối đa 100 ký tự.")]
    [Display(Name = "Người báo")]
    public string ReportedBy { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập mô tả hỏng hóc.")]
    [StringLength(500, ErrorMessage = "Mô tả hỏng hóc tối đa 500 ký tự.")]
    [Display(Name = "Mô tả hỏng hóc")]
    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Hãy chọn mức độ hỏng.")]
    [Display(Name = "Mức độ hỏng")]
    public BreakdownSeverity Severity { get; set; } = BreakdownSeverity.Medium;
}
