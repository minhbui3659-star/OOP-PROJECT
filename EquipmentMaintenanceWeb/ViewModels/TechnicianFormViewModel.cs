using System.ComponentModel.DataAnnotations;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form thêm, sửa kỹ thuật viên.</summary>
public class TechnicianFormViewModel
{
    [Required(ErrorMessage = "Hãy nhập mã.")]
    [StringLength(20, ErrorMessage = "Mã tối đa 20 ký tự.")]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "Mã chỉ gồm chữ không dấu, số và dấu gạch ngang.")]
    [Display(Name = "Mã kỹ thuật viên")]
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập họ tên.")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    [Display(Name = "Họ tên")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập chuyên môn.")]
    [StringLength(50, ErrorMessage = "Chuyên môn tối đa 50 ký tự.")]
    [Display(Name = "Chuyên môn")]
    public string Specialty { get; set; } = "";
}
