using System.ComponentModel.DataAnnotations;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form hoàn thành lệnh (UC-05).</summary>
public class CompleteWorkOrderViewModel
{
    [Required]
    public string WorkOrderId { get; set; } = "";

    public List<UsedPartLineViewModel> Lines { get; set; } = [];
}
