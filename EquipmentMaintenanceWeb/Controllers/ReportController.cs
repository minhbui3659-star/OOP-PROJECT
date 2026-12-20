using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>F1.5.x (UC-07): báo cáo.</summary>
[Authorize(Roles = "MaintenanceManager")]
public class ReportController : Controller
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    public IActionResult MostFailedEquipment(MostFailedEquipmentViewModel vm)
    {
        if (ModelState.IsValid)
        {
            vm.Items = _reportService.GetMostFailedEquipment(vm.From, vm.To, vm.Top);
        }

        return View(vm);
    }

    public IActionResult MonthlySparePartCost(MonthlyCostViewModel vm)
    {
        if (ModelState.IsValid)
        {
            vm.Items = _reportService.GetMonthlySparePartCost(vm.Year);
        }

        return View(vm);
    }
}
