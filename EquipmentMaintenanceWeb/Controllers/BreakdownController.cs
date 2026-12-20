using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>F1.3.1 (UC-03): báo hỏng.</summary>
[Authorize(Roles = "MaintenanceManager,Operator")]
public class BreakdownController : Controller
{
    private readonly IBreakdownService _breakdownService;
    private readonly IEquipmentService _equipmentService;

    public BreakdownController(IBreakdownService breakdownService, IEquipmentService equipmentService)
    {
        _breakdownService = breakdownService;
        _equipmentService = equipmentService;
    }

    [Authorize(Roles = "MaintenanceManager")]
    public IActionResult Index()
    {
        LoadEquipmentNames();
        return View(_breakdownService.GetAll());
    }

    public IActionResult Details(string id)
    {
        try
        {
            LoadEquipmentNames();
            ViewBag.WorkOrderId = _breakdownService.GetWorkOrderIdForReport(id);
            return View(_breakdownService.GetById(id));
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "Home");
        }
    }

    [Authorize(Roles = "Operator")]
    public IActionResult ReportBreakdown()
        => ShowForm(new ReportBreakdownViewModel { ReportedBy = User.Identity?.Name ?? "" });

    [HttpPost]
    [Authorize(Roles = "Operator")]
    [ValidateAntiForgeryToken]
    public IActionResult ReportBreakdown(ReportBreakdownViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm);
        }

        try
        {
            var result = _breakdownService.SubmitBreakdownReport(vm.EquipmentId, vm.ReportedBy, vm.Description, vm.Severity);
            TempData["Success"] = $"Đã gửi phiếu {result.BreakdownReportId}, lệnh sửa chữa {result.WorkOrderId}.";
            return RedirectToAction("Details", "Breakdown", new { id = result.BreakdownReportId });
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowForm(vm);
        }
    }

    private ViewResult ShowForm(ReportBreakdownViewModel vm)
    {
        ViewBag.Equipments = _equipmentService.GetAll()
            .Select(e => new SelectListItem($"{e.Id} - {e.Name} ({DisplayText.Label(e.Status)})", e.Id)).ToList();
        return View(nameof(ReportBreakdown), vm);
    }

    private void LoadEquipmentNames()
        => ViewBag.EquipmentNames = _equipmentService.GetAll().ToDictionary(e => e.Id, e => e.Name);
}
