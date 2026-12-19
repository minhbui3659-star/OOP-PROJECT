namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>
/// QT-04: kỹ thuật viên đã giữ đủ N lệnh đang mở.
/// </summary>
public class TechnicianWorkloadExceededException : DomainValidationException
{
    public TechnicianWorkloadExceededException(string message) : base(message)
    {
    }
}
