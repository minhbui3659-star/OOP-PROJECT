using System.ComponentModel.DataAnnotations;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form giao lệnh (UC-04).</summary>
public class AssignWorkOrderViewModel
{
    [Required]
    public string WorkOrderId { get; set; } = "";

    [Required(ErrorMessage = "Hãy chọn kỹ thuật viên.")]
    [Display(Name = "Kỹ thuật viên")]
    public string TechnicianId { get; set; } = "";
}
