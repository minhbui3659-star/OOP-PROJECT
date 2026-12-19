namespace EquipmentMaintenanceWeb.Options;

/// <summary>
/// Cấu hình đọc từ mục "Maintenance" trong appsettings.json qua IOptions&lt;MaintenanceOptions&gt;.
/// </summary>
public class MaintenanceOptions
{
    public const string SectionName = "Maintenance";

    /// <summary>Thư mục chứa các file JSON, ghép với AppContext.BaseDirectory.</summary>
    public string DataDirectory { get; set; } = "Data";

    /// <summary>QT-04: số N lệnh đang mở tối đa của một kỹ thuật viên.</summary>
    public int MaxOpenWorkOrdersPerTechnician { get; set; } = 3;

    /// <summary>F1.2.2: số ngày tới để coi một lịch là "đến hạn".</summary>
    public int DueSoonDays { get; set; } = 7;
}
