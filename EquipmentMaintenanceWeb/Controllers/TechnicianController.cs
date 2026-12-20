using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>F1.1.2: kỹ thuật viên.</summary>
[Authorize(Roles = "MaintenanceManager")]
public class TechnicianController : Controller
{
    private readonly ITechnicianService _technicianService;

    public TechnicianController(ITechnicianService technicianService)
    {
        _technicianService = technicianService;
    }

    public IActionResult Index() => View(_technicianService.GetAll());

    public IActionResult Create() => ShowForm(new TechnicianFormViewModel(), isEdit: false);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TechnicianFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: false);
        }

        try
        {
            _technicianService.Create(vm.Id, vm.FullName, vm.Specialty);
            TempData["Success"] = $"Đã thêm kỹ thuật viên {vm.Id}.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowForm(vm, isEdit: false);
        }
    }

    public IActionResult Edit(string id)
    {
        try
        {
            var technician = _technicianService.GetById(id);
            return ShowForm(new TechnicianFormViewModel
            {
                Id = technician.Id,
                FullName = technician.FullName,
                Specialty = technician.Specialty
            }, isEdit: true);
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(TechnicianFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: true);
        }

        try
        {
            _technicianService.Update(vm.Id, vm.FullName, vm.Specialty);
            TempData["Success"] = $"Đã cập nhật kỹ thuật viên {vm.Id}.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowForm(vm, isEdit: true);
        }
    }

    private ViewResult ShowForm(TechnicianFormViewModel vm, bool isEdit)
    {
        ViewBag.IsEdit = isEdit;
        return View("Form", vm);
    }
}
