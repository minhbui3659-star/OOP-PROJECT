using System.Security.Claims;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>F1.3.2 – F1.3.4 (UC-04, UC-05): lệnh công việc.</summary>
[Authorize(Roles = "MaintenanceManager,Technician")]
public class WorkOrderController : Controller
{
    private readonly IWorkOrderService _workOrderService;
    private readonly IEquipmentService _equipmentService;
    private readonly ITechnicianService _technicianService;
    private readonly ISparePartService _sparePartService;

    public WorkOrderController(
        IWorkOrderService workOrderService,
        IEquipmentService equipmentService,
        ITechnicianService technicianService,
        ISparePartService sparePartService)
    {
        _workOrderService = workOrderService;
        _equipmentService = equipmentService;
        _technicianService = technicianService;
        _sparePartService = sparePartService;
    }

    private string TechnicianId => User.FindFirstValue("TechnicianId") ?? "";

    public IActionResult Index()
    {
        LoadNames();
        var workOrders = User.IsInRole("Technician")
            ? _workOrderService.GetByTechnician(TechnicianId)
            : _workOrderService.GetAll();
        return View(workOrders);
    }

    public IActionResult Details(string id)
    {
        try
        {
            var workOrder = _workOrderService.GetById(id);
            if (User.IsInRole("Technician") && workOrder.TechnicianId != TechnicianId)
            {
                return Forbid();
            }

            LoadNames();
            ViewBag.PartNames = _sparePartService.GetAll().ToDictionary(p => p.Id, p => p.Name);
            return View(workOrder);
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [Authorize(Roles = "MaintenanceManager")]
    public IActionResult Assign(string id) => ShowAssign(new AssignWorkOrderViewModel { WorkOrderId = id });

    [HttpPost]
    [Authorize(Roles = "MaintenanceManager")]
    [ValidateAntiForgeryToken]
    public IActionResult Assign(AssignWorkOrderViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowAssign(vm);
        }

        try
        {
            _workOrderService.AssignTechnician(vm.WorkOrderId, vm.TechnicianId);
            TempData["Success"] = $"Đã giao lệnh {vm.WorkOrderId} cho {vm.TechnicianId}.";
            return RedirectToAction(nameof(Details), new { id = vm.WorkOrderId });
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowAssign(vm);
        }
    }

    [HttpPost]
    [Authorize(Roles = "Technician")]
    [ValidateAntiForgeryToken]
    public IActionResult Start(string id)
    {
        try
        {
            _workOrderService.StartWorkOrder(id, TechnicianId);
            TempData["Success"] = $"Đã bắt đầu lệnh {id}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [Authorize(Roles = "MaintenanceManager")]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(string id)
    {
        try
        {
            _workOrderService.CancelWorkOrder(id);
            TempData["Success"] = $"Đã hủy lệnh {id}.";
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Technician")]
    public IActionResult Complete(string id) => ShowComplete(new CompleteWorkOrderViewModel { WorkOrderId = id });

    [HttpPost]
    [Authorize(Roles = "Technician")]
    [ValidateAntiForgeryToken]
    public IActionResult Complete(CompleteWorkOrderViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return ShowComplete(vm);
        }

        try
        {
            var usedParts = vm.Lines.Select(l => new UsedPartRequest(l.SparePartId, l.Quantity)).ToList();
            _workOrderService.CompleteWorkOrder(vm.WorkOrderId, TechnicianId, usedParts);
            TempData["Success"] = $"Đã hoàn thành lệnh {vm.WorkOrderId}.";
            return RedirectToAction(nameof(Details), new { id = vm.WorkOrderId });
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return ShowComplete(vm);
        }
    }

    private IActionResult ShowAssign(AssignWorkOrderViewModel vm)
    {
        try
        {
            LoadNames();
            ViewBag.WorkOrder = _workOrderService.GetById(vm.WorkOrderId);
            ViewBag.Technicians = _technicianService.GetAll()
                .Select(t => new SelectListItem($"{t.Id} - {t.FullName} ({t.Specialty})", t.Id)).ToList();
            return View(nameof(Assign), vm);
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    private IActionResult ShowComplete(CompleteWorkOrderViewModel vm)
    {
        try
        {
            var workOrder = _workOrderService.GetById(vm.WorkOrderId);
            if (workOrder.TechnicianId != TechnicianId)
            {
                return Forbid();
            }

            LoadNames();
            ViewBag.WorkOrder = workOrder;
            ViewBag.Parts = _sparePartService.GetAll()
                .Select(p => new SelectListItem($"{p.Id} - {p.Name} (còn {p.StockQuantity})", p.Id)).ToList();
            return View(nameof(Complete), vm);
        }
        catch (DomainValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    private void LoadNames()
    {
        ViewBag.EquipmentNames = _equipmentService.GetAll().ToDictionary(e => e.Id, e => e.Name);
        ViewBag.TechnicianNames = _technicianService.GetAll().ToDictionary(t => t.Id, t => t.FullName);
    }
}
