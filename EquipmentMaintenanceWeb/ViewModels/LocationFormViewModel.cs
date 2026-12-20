using System.ComponentModel.DataAnnotations;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form thêm, sửa vị trí.</summary>
public class LocationFormViewModel
{
    [Required(ErrorMessage = "Hãy nhập mã.")]
    [StringLength(20, ErrorMessage = "Mã tối đa 20 ký tự.")]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "Mã chỉ gồm chữ không dấu, số và dấu gạch ngang.")]
    [Display(Name = "Mã vị trí")]
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập tên vị trí.")]
    [StringLength(100, ErrorMessage = "Tên vị trí tối đa 100 ký tự.")]
    [Display(Name = "Tên vị trí")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập bộ phận quản lý.")]
    [StringLength(100, ErrorMessage = "Bộ phận quản lý tối đa 100 ký tự.")]
    [Display(Name = "Bộ phận quản lý")]
    public string Department { get; set; } = "";
}
