using System.ComponentModel.DataAnnotations;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Một dòng phụ tùng trên form hoàn thành.</summary>
public class UsedPartLineViewModel
{
    [Required(ErrorMessage = "Hãy chọn phụ tùng.")]
    [Display(Name = "Phụ tùng")]
    public string SparePartId { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập số lượng.")]
    [Range(1, 100000, ErrorMessage = "Số lượng từ 1 đến 100.000.")]
    [Display(Name = "Số lượng")]
    public int Quantity { get; set; } = 1;
}
