namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>QT-02: chuyển trạng thái lệnh không hợp lệ.</summary>
public class InvalidStateTransitionException : DomainValidationException
{
    public InvalidStateTransitionException(string message) : base(message)
    {
    }
}
