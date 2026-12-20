namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>QT-01, QT-07, QT-08: sai trạng thái thiết bị.</summary>
public class InvalidEquipmentException : DomainValidationException
{
    public InvalidEquipmentException(string message) : base(message)
    {
    }
}
