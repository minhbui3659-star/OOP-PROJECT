using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>F1.2.x (UC-02): lịch bảo trì.</summary>
[Authorize(Roles = "MaintenanceManager")]
public class ScheduleController : Controller
{
    private readonly IScheduleService _scheduleService;
    private readonly IEquipmentService _equipmentService;

    public ScheduleController(IScheduleService scheduleService, IEquipmentService equipmentService)
    {
        _scheduleService = scheduleService;
        _equipmentService = equipmentService;
    }

    public IActionResult Index()
    {
        LoadEquipmentNames();
        return View(_scheduleService.GetAll());
    }

    /// <summary>F1.2.2: lịch đến hạn.</summary>
    public IActionResult Due()
    {
        LoadEquipmentNames();
        return View(_scheduleService.GetDueSchedules(DateOnly.FromDateTime(DateTime.Today)));
    }

    public IActionResult Create() => ShowForm(new ScheduleFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ScheduleFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm);
        }

        try
        {
            var id = _scheduleService.CreateSchedule(vm.EquipmentId, vm.CycleType, vm.CycleValue);
            TempData["Success"] = $"Đã lập lịch {id}.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowForm(vm);
        }
    }

    /// <summary>F1.2.3: sinh lệnh từ lịch.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult GenerateWorkOrder(string id)
    {
        try
        {
            var workOrderId = _scheduleService.GeneratePreventiveWorkOrder(id);
            TempData["Success"] = $"Đã sinh lệnh {workOrderId} từ lịch {id}.";
            return RedirectToAction("Details", "WorkOrder", new { id = workOrderId });
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    private ViewResult ShowForm(ScheduleFormViewModel vm)
    {
        ViewBag.Equipments = _equipmentService.GetAll()
            .Select(e => new SelectListItem($"{e.Id} - {e.Name} ({DisplayText.Label(e.Status)})", e.Id)).ToList();
        return View(nameof(Create), vm);
    }

    private void LoadEquipmentNames()
        => ViewBag.EquipmentNames = _equipmentService.GetAll().ToDictionary(e => e.Id, e => e.Name);
}
