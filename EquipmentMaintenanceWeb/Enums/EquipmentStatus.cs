namespace EquipmentMaintenanceWeb.Enums;

/// <summary>
/// Trạng thái thiết bị (D1). Chỉ đổi qua hàm nghiệp vụ của EquipmentAsset:
/// MarkAsBroken (QT-06), MarkAsActive (QT-07), Decommission (trạng thái cuối).
/// </summary>
public enum EquipmentStatus
{
    Active,
    Broken,
    Decommissioned
}
