namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>
/// QT-01, QT-07, QT-08: thao tác không hợp lệ với trạng thái hiện tại của thiết bị.
/// </summary>
public class InvalidEquipmentException : DomainValidationException
{
    public InvalidEquipmentException(string message) : base(message)
    {
    }
}
