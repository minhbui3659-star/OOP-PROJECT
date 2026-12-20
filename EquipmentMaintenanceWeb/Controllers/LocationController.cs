using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>F1.1.3: vị trí.</summary>
[Authorize(Roles = "MaintenanceManager")]
public class LocationController : Controller
{
    private readonly ICatalogService _catalogService;

    public LocationController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public IActionResult Index() => View(_catalogService.GetLocations());

    public IActionResult Create() => ShowForm(new LocationFormViewModel(), isEdit: false);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(LocationFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: false);
        }

        try
        {
            _catalogService.CreateLocation(vm.Id, vm.Name, vm.Department);
            TempData["Success"] = $"Đã thêm vị trí {vm.Id}.";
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
            var location = _catalogService.GetLocationById(id);
            return ShowForm(new LocationFormViewModel
            {
                Id = location.Id,
                Name = location.Name,
                Department = location.Department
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
    public IActionResult Edit(LocationFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: true);
        }

        try
        {
            _catalogService.UpdateLocation(vm.Id, vm.Name, vm.Department);
            TempData["Success"] = $"Đã cập nhật vị trí {vm.Id}.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowForm(vm, isEdit: true);
        }
    }

    private ViewResult ShowForm(LocationFormViewModel vm, bool isEdit)
    {
        ViewBag.IsEdit = isEdit;
        return View("Form", vm);
    }
}
