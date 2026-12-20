using System.ComponentModel.DataAnnotations;
using EquipmentMaintenanceWeb.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Báo cáo chi phí phụ tùng (F1.5.2).</summary>
public class MonthlyCostViewModel
{
    [Required(ErrorMessage = "Hãy nhập năm.")]
    [Range(2000, 2100, ErrorMessage = "Năm từ 2000 đến 2100.")]
    [Display(Name = "Năm")]
    public int Year { get; set; } = DateTime.Today.Year;

    [BindNever]
    public IReadOnlyList<MonthlySparePartCostItem> Items { get; set; } = [];
}
