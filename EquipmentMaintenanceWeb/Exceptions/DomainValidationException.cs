namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>Lỗi nghiệp vụ gốc.</summary>
public class DomainValidationException : Exception
{
    public DomainValidationException(string message) : base(message)
    {
    }
}
