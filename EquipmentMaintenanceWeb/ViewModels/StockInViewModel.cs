using System.ComponentModel.DataAnnotations;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form nhập kho (UC-06).</summary>
public class StockInViewModel
{
    [Required]
    public string SparePartId { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập số lượng nhập.")]
    [Range(1, 100000, ErrorMessage = "Số lượng từ 1 đến 100.000.")]
    [Display(Name = "Số lượng nhập")]
    public int Quantity { get; set; } = 1;
}
