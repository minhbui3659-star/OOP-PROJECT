using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>F1.4.x (UC-06): kho phụ tùng.</summary>
[Authorize(Roles = "MaintenanceManager")]
public class SparePartController : Controller
{
    private readonly ISparePartService _sparePartService;
    private readonly ICatalogService _catalogService;

    public SparePartController(ISparePartService sparePartService, ICatalogService catalogService)
    {
        _sparePartService = sparePartService;
        _catalogService = catalogService;
    }

    public IActionResult Index()
    {
        LoadSupplierNames();
        return View(_sparePartService.GetAll());
    }

    /// <summary>F1.4.3: tồn kho thấp.</summary>
    public IActionResult LowStock()
    {
        LoadSupplierNames();
        return View(_sparePartService.GetLowStockParts());
    }

    public IActionResult Create() => ShowForm(new SparePartFormViewModel { StockQuantity = 0 }, isEdit: false);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(SparePartFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: false);
        }

        try
        {
            _sparePartService.Create(vm.Id, vm.Name, vm.UnitPrice, vm.StockQuantity ?? 0, vm.MinimumStockLevel, vm.SupplierId);
            TempData["Success"] = $"Đã thêm phụ tùng {vm.Id}.";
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
            var part = _sparePartService.GetById(id);
            return ShowForm(new SparePartFormViewModel
            {
                Id = part.Id,
                Name = part.Name,
                UnitPrice = part.UnitPrice,
                MinimumStockLevel = part.MinimumStockLevel,
                SupplierId = part.SupplierId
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
    public IActionResult Edit(SparePartFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowForm(vm, isEdit: true);
        }

        try
        {
            _sparePartService.Update(vm.Id, vm.Name, vm.UnitPrice, vm.MinimumStockLevel, vm.SupplierId);
            TempData["Success"] = $"Đã cập nhật phụ tùng {vm.Id}.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowForm(vm, isEdit: true);
        }
    }

    public IActionResult StockIn(string id) => ShowStockIn(new StockInViewModel { SparePartId = id });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult StockIn(StockInViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowStockIn(vm);
        }

        try
        {
            _sparePartService.StockIn(vm.SparePartId, vm.Quantity);
            TempData["Success"] = $"Đã nhập {vm.Quantity} cho phụ tùng {vm.SparePartId}.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowStockIn(vm);
        }
    }

    private IActionResult ShowStockIn(StockInViewModel vm)
    {
        try
        {
            ViewBag.Part = _sparePartService.GetById(vm.SparePartId);
            return View(nameof(StockIn), vm);
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    private ViewResult ShowForm(SparePartFormViewModel vm, bool isEdit)
    {
        ViewBag.IsEdit = isEdit;
        ViewBag.Suppliers = _catalogService.GetSuppliers()
            .Select(s => new SelectListItem($"{s.Id} - {s.Name}", s.Id)).ToList();
        return View("Form", vm);
    }

    private void LoadSupplierNames()
        => ViewBag.SupplierNames = _catalogService.GetSuppliers().ToDictionary(s => s.Id, s => s.Name);
}
