namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>
/// QT-03: số lượng xuất vượt tồn kho phụ tùng.
/// </summary>
public class InsufficientSparePartException : DomainValidationException
{
    public InsufficientSparePartException(string message) : base(message)
    {
    }
}
