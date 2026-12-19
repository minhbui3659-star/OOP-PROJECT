namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>
/// UC-05 E3: kỹ thuật viên thao tác lệnh không được giao cho mình.
/// </summary>
public class WorkOrderAccessDeniedException : DomainValidationException
{
    public WorkOrderAccessDeniedException(string message) : base(message)
    {
    }
}
