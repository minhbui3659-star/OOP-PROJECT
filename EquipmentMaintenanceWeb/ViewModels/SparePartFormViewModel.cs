using System.ComponentModel.DataAnnotations;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form thêm, sửa phụ tùng.</summary>
public class SparePartFormViewModel
{
    [Required(ErrorMessage = "Hãy nhập mã.")]
    [StringLength(20, ErrorMessage = "Mã tối đa 20 ký tự.")]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "Mã chỉ gồm chữ không dấu, số và dấu gạch ngang.")]
    [Display(Name = "Mã phụ tùng")]
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập tên phụ tùng.")]
    [StringLength(100, ErrorMessage = "Tên phụ tùng tối đa 100 ký tự.")]
    [Display(Name = "Tên phụ tùng")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập đơn giá.")]
    [Range(typeof(decimal), "0.01", "1000000000", ErrorMessage = "Đơn giá từ 0.01 đến 1.000.000.000.")]
    [Display(Name = "Đơn giá")]
    public decimal UnitPrice { get; set; }

    [Range(0, 100000, ErrorMessage = "Tồn kho từ 0 đến 100.000.")]
    [Display(Name = "Tồn kho ban đầu")]
    public int? StockQuantity { get; set; }

    [Required(ErrorMessage = "Hãy nhập tồn tối thiểu.")]
    [Range(0, 100000, ErrorMessage = "Tồn tối thiểu từ 0 đến 100.000.")]
    [Display(Name = "Tồn tối thiểu")]
    public int MinimumStockLevel { get; set; }

    [Required(ErrorMessage = "Hãy chọn nhà cung cấp.")]
    [Display(Name = "Nhà cung cấp")]
    public string SupplierId { get; set; } = "";
}
