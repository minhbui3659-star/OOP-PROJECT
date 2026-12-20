using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>F1.1.3: nhà cung cấp.</summary>
[Authorize(Roles = "MaintenanceManager")]
public class SupplierController : Controller
{
    private readonly ICatalogService _catalogService;

    public SupplierController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public IActionResult Index() => View(_catalogService.GetSuppliers());

    public IActionResult Create() => ShowForm(new SupplierFormViewModel(), isEdit: false);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(SupplierFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: false);
        }

        try
        {
            _catalogService.CreateSupplier(vm.Id, vm.Name, vm.PhoneNumber);
            TempData["Success"] = $"Đã thêm nhà cung cấp {vm.Id}.";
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
            var supplier = _catalogService.GetSupplierById(id);
            return ShowForm(new SupplierFormViewModel
            {
                Id = supplier.Id,
                Name = supplier.Name,
                PhoneNumber = supplier.PhoneNumber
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
    public IActionResult Edit(SupplierFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: true);
        }

        try
        {
            _catalogService.UpdateSupplier(vm.Id, vm.Name, vm.PhoneNumber);
            TempData["Success"] = $"Đã cập nhật nhà cung cấp {vm.Id}.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowForm(vm, isEdit: true);
        }
    }

    private ViewResult ShowForm(SupplierFormViewModel vm, bool isEdit)
    {
        ViewBag.IsEdit = isEdit;
        return View("Form", vm);
    }
}
