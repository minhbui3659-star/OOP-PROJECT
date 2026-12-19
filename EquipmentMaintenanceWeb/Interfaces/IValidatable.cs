namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// Đối tượng tự kiểm tra bất biến; vi phạm ném DomainValidationException.
/// </summary>
public interface IValidatable
{
    void Validate();
}
