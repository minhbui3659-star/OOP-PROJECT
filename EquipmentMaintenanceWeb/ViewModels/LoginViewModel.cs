using System.ComponentModel.DataAnnotations;
using EquipmentMaintenanceWeb.Enums;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form đăng nhập.</summary>
public class LoginViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Hãy chọn vai trò.")]
    [Display(Name = "Vai trò")]
    public UserRole? Role { get; set; }

    [Display(Name = "Kỹ thuật viên")]
    public string? TechnicianId { get; set; }

    [StringLength(100, ErrorMessage = "Tên tối đa 100 ký tự.")]
    [Display(Name = "Tên hiển thị")]
    public string? DisplayName { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Role == UserRole.Technician && string.IsNullOrEmpty(TechnicianId))
        {
            yield return new ValidationResult("Hãy chọn kỹ thuật viên.", [nameof(TechnicianId)]);
        }
    }
}
