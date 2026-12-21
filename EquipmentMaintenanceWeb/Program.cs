using System.ComponentModel;
using System.Diagnostics;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Options;
using EquipmentMaintenanceWeb.Repositories;
using EquipmentMaintenanceWeb.Services;
using EquipmentMaintenanceWeb.Services.Strategies;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MaintenanceOptions>(builder.Configuration.GetSection(MaintenanceOptions.SectionName));

// Tầng 4
builder.Services.AddSingleton(typeof(IRepository<>), typeof(JsonRepository<>));

// Tầng 3
builder.Services.AddSingleton<IScheduleCalculationStrategy, CalendarDaysStrategy>();
builder.Services.AddSingleton<IScheduleCalculationStrategy, OperatingHoursStrategy>();
builder.Services.AddSingleton<IScheduleCalculationStrategy, CalendarMonthsStrategy>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();
builder.Services.AddScoped<ITechnicianService, TechnicianService>();
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<IBreakdownService, BreakdownService>();
builder.Services.AddScoped<IWorkOrderService, WorkOrderService>();
builder.Services.AddScoped<ISparePartService, SparePartService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Đăng nhập
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/AccessDenied";
});
builder.Services.AddAuthorization();

builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new AuthorizeFilter());

    var messages = o.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Không được để trống.");
    messages.SetValueMustBeANumberAccessor(_ => "Phải nhập số.");
    messages.SetAttemptedValueIsInvalidAccessor((value, _) => $"Giá trị '{value}' không hợp lệ.");
    messages.SetValueIsInvalidAccessor(value => $"Giá trị '{value}' không hợp lệ.");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    // Bản đóng gói: tự mở trình duyệt
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        var url = app.Urls.FirstOrDefault() ?? "http://localhost:5000";
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            app.Logger.LogInformation("Đã mở trình duyệt tại {Url}", url);
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or PlatformNotSupportedException)
        {
            app.Logger.LogWarning("Không mở được trình duyệt, hãy tự mở {Url}: {Message}", url, ex.Message);
        }
    });
}

// Số thập phân dùng dấu chấm
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures("en-US")
    .AddSupportedUICultures("en-US"));

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
