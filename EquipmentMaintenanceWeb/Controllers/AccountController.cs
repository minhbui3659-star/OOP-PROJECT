using System.Security.Claims;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EquipmentMaintenanceWeb.Controllers;

/// <summary>Đăng nhập chọn vai trò, không mật khẩu.</summary>
public class AccountController : Controller
{
    private readonly ITechnicianService _technicianService;

    public AccountController(ITechnicianService technicianService)
    {
        _technicianService = technicianService;
    }

    [AllowAnonymous]
    public IActionResult Login()
    {
        LoadTechnicians();
        return View(new LoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var identity = new ClaimsIdentity(CreateClaims(vm), CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
                return RedirectToAction("Index", "Home");
            }
            catch (DomainValidationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        LoadTechnicians();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccessDenied() => View();

    private List<Claim> CreateClaims(LoginViewModel vm)
    {
        var role = vm.Role!.Value;
        var claims = new List<Claim> { new(ClaimTypes.Role, role.ToString()) };

        if (role == UserRole.Technician)
        {
            var technician = _technicianService.GetById(vm.TechnicianId!);
            claims.Add(new Claim(ClaimTypes.Name, technician.FullName));
            claims.Add(new Claim("TechnicianId", technician.Id));
        }
        else if (role == UserRole.Operator && !string.IsNullOrWhiteSpace(vm.DisplayName))
        {
            claims.Add(new Claim(ClaimTypes.Name, vm.DisplayName.Trim()));
        }
        else
        {
            claims.Add(new Claim(ClaimTypes.Name, DisplayText.Label(role)));
        }

        return claims;
    }

    private void LoadTechnicians()
        => ViewBag.Technicians = _technicianService.GetAll()
            .Select(t => new SelectListItem($"{t.Id} - {t.FullName}", t.Id)).ToList();
}
