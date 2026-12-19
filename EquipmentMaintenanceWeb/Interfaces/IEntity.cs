namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// Đối tượng có mã định danh duy nhất, lưu được qua IRepository&lt;T&gt; (D1..D6).
/// </summary>
public interface IEntity
{
    string Id { get; }
}
