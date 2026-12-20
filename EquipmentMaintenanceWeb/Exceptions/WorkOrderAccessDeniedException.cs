namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>UC-05 E3: lệnh không giao cho kỹ thuật viên này.</summary>
public class WorkOrderAccessDeniedException : DomainValidationException
{
    public WorkOrderAccessDeniedException(string message) : base(message)
    {
    }
}
