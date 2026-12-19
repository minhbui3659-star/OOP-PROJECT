namespace EquipmentMaintenanceWeb.Exceptions;

/// <summary>
/// Lỗi nghiệp vụ gốc: vi phạm bất biến, trùng mã, không tìm thấy đối tượng.
/// Thông báo tiếng Việt, hiển thị được thẳng cho người dùng.
/// </summary>
public class DomainValidationException : Exception
{
    public DomainValidationException(string message) : base(message)
    {
    }
}
