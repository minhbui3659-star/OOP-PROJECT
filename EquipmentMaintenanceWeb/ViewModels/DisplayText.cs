using System.Globalization;
using EquipmentMaintenanceWeb.Enums;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Nhãn tiếng Việt và màu badge.</summary>
public static class DisplayText
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    public static string Label(EquipmentStatus status) => status switch
    {
        EquipmentStatus.Active => "Đang hoạt động",
        EquipmentStatus.Broken => "Đang hỏng",
        EquipmentStatus.Decommissioned => "Đã thanh lý",
        _ => status.ToString()
    };

    public static string Badge(EquipmentStatus status) => status switch
    {
        EquipmentStatus.Active => "text-bg-success",
        EquipmentStatus.Broken => "text-bg-danger",
        _ => "text-bg-secondary"
    };

    public static string Label(WorkOrderStatus status) => status switch
    {
        WorkOrderStatus.New => "Mới",
        WorkOrderStatus.Assigned => "Đã giao",
        WorkOrderStatus.InProgress => "Đang thực hiện",
        WorkOrderStatus.Completed => "Hoàn thành",
        WorkOrderStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };

    public static string Badge(WorkOrderStatus status) => status switch
    {
        WorkOrderStatus.Assigned => "text-bg-primary",
        WorkOrderStatus.InProgress => "text-bg-warning",
        WorkOrderStatus.Completed => "text-bg-success",
        WorkOrderStatus.Cancelled => "text-bg-secondary",
        _ => "text-bg-light border"
    };

    public static string Label(BreakdownSeverity severity) => severity switch
    {
        BreakdownSeverity.Low => "Nhẹ",
        BreakdownSeverity.Medium => "Trung bình",
        BreakdownSeverity.High => "Nặng",
        BreakdownSeverity.Critical => "Nghiêm trọng",
        _ => severity.ToString()
    };

    public static string Badge(BreakdownSeverity severity)
        => severity == BreakdownSeverity.Critical ? "text-bg-danger" : "text-bg-light border";

    public static string Label(ScheduleCycleType type) => type switch
    {
        ScheduleCycleType.ByDays => "Theo ngày",
        ScheduleCycleType.ByOperatingHours => "Theo giờ vận hành",
        ScheduleCycleType.ByCalendarMonths => "Theo tháng",
        _ => type.ToString()
    };

    /// <summary>Đơn vị của giá trị chu kỳ.</summary>
    public static string Unit(ScheduleCycleType type) => type switch
    {
        ScheduleCycleType.ByDays => "ngày",
        ScheduleCycleType.ByOperatingHours => "giờ vận hành",
        ScheduleCycleType.ByCalendarMonths => "tháng",
        _ => type.ToString()
    };

    public static string Label(UserRole role) => role switch
    {
        UserRole.MaintenanceManager => "Quản lý bảo trì",
        UserRole.Technician => "Kỹ thuật viên",
        UserRole.Operator => "Nhân viên vận hành",
        _ => role.ToString()
    };

    public static string Money(decimal value) => value.ToString("#,##0.##", Vietnamese) + "\u00a0đ";

    public static string Number(double value) => value.ToString("#,##0.##", Vietnamese);
}
