namespace EquipmentMaintenanceWeb.Options;

/// <summary>Mục "Maintenance" trong appsettings.json.</summary>
public class MaintenanceOptions
{
    public const string SectionName = "Maintenance";

    /// <summary>Thư mục chứa file JSON.</summary>
    public string DataDirectory { get; set; } = "Data";

    /// <summary>QT-04: số lệnh mở tối đa.</summary>
    public int MaxOpenWorkOrdersPerTechnician { get; set; } = 3;

    /// <summary>F1.2.2: số ngày báo trước.</summary>
    public int DueSoonDays { get; set; } = 7;
}
