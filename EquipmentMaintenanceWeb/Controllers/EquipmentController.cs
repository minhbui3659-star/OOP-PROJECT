using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>F1.1.1 (UC-01): thiết bị.</summary>
[Authorize(Roles = "MaintenanceManager")]
public class EquipmentController : Controller
{
    private readonly IEquipmentService _equipmentService;
    private readonly ICatalogService _catalogService;

    public EquipmentController(IEquipmentService equipmentService, ICatalogService catalogService)
    {
        _equipmentService = equipmentService;
        _catalogService = catalogService;
    }

    public IActionResult Index()
    {
        LoadNames();
        return View(_equipmentService.GetAll());
    }

    public IActionResult Details(string id)
    {
        try
        {
            LoadNames();
            return View(_equipmentService.GetById(id));
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    public IActionResult Create() => ShowForm(new EquipmentFormViewModel(), isEdit: false);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(EquipmentFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: false);
        }

        try
        {
            if (vm.AssetType == EquipmentFormViewModel.Electrical)
            {
                _equipmentService.CreateElectrical(vm.Id, vm.Name, vm.LocationId, vm.SupplierId, vm.InstalledDate,
                    vm.OperatingHours, vm.AverageDailyHours, vm.PowerRatingKw!.Value, vm.VoltageV!.Value);
            }
            else
            {
                _equipmentService.CreateMechanical(vm.Id, vm.Name, vm.LocationId, vm.SupplierId, vm.InstalledDate,
                    vm.OperatingHours, vm.AverageDailyHours, vm.LoadCapacityKg!.Value);
            }

            TempData["Success"] = $"Đã thêm thiết bị {vm.Id}.";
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
            return ShowForm(ToViewModel(_equipmentService.GetById(id)), isEdit: true);
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(EquipmentFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: true);
        }

        try
        {
            _equipmentService.Update(vm.Id, vm.Name, vm.LocationId, vm.SupplierId, vm.OperatingHours, vm.AverageDailyHours);
            TempData["Success"] = $"Đã cập nhật thiết bị {vm.Id}.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowForm(vm, isEdit: true);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Decommission(string id)
    {
        try
        {
            _equipmentService.Decommission(id);
            TempData["Success"] = $"Đã thanh lý thiết bị {id}.";
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private static EquipmentFormViewModel ToViewModel(EquipmentAsset equipment)
    {
        var electrical = equipment as ElectricalEquipment;
        return new EquipmentFormViewModel
        {
            Id = equipment.Id,
            Name = equipment.Name,
            AssetType = electrical != null ? EquipmentFormViewModel.Electrical : EquipmentFormViewModel.Mechanical,
            LocationId = equipment.LocationId,
            SupplierId = equipment.SupplierId,
            InstalledDate = equipment.InstalledDate,
            OperatingHours = equipment.OperatingHours,
            AverageDailyHours = equipment.AverageDailyHours,
            PowerRatingKw = electrical?.PowerRatingKw,
            VoltageV = electrical?.VoltageV,
            LoadCapacityKg = (equipment as MechanicalEquipment)?.LoadCapacityKg
        };
    }

    private ViewResult ShowForm(EquipmentFormViewModel vm, bool isEdit)
    {
        ViewBag.IsEdit = isEdit;
        ViewBag.Locations = _catalogService.GetLocations()
            .Select(l => new SelectListItem($"{l.Id} - {l.Name}", l.Id)).ToList();
        ViewBag.Suppliers = _catalogService.GetSuppliers()
            .Select(s => new SelectListItem($"{s.Id} - {s.Name}", s.Id)).ToList();
        return View("Form", vm);
    }

    private void LoadNames()
    {
        ViewBag.LocationNames = _catalogService.GetLocations().ToDictionary(l => l.Id, l => l.Name);
        ViewBag.SupplierNames = _catalogService.GetSuppliers().ToDictionary(s => s.Id, s => s.Name);
    }
}
