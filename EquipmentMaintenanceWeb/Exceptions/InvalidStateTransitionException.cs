namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>
/// QT-02: chuyển trạng thái lệnh công việc không có trong bảng AllowedTransitions.
/// </summary>
public class InvalidStateTransitionException : DomainValidationException
{
    public InvalidStateTransitionException(string message) : base(message)
    {
    }
}
