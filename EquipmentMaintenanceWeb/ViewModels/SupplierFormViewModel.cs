using System.ComponentModel.DataAnnotations;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form thêm, sửa nhà cung cấp.</summary>
public class SupplierFormViewModel
{
    [Required(ErrorMessage = "Hãy nhập mã.")]
    [StringLength(20, ErrorMessage = "Mã tối đa 20 ký tự.")]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "Mã chỉ gồm chữ không dấu, số và dấu gạch ngang.")]
    [Display(Name = "Mã nhà cung cấp")]
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập tên nhà cung cấp.")]
    [StringLength(100, ErrorMessage = "Tên nhà cung cấp tối đa 100 ký tự.")]
    [Display(Name = "Tên nhà cung cấp")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập số điện thoại.")]
    [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = "";
}
