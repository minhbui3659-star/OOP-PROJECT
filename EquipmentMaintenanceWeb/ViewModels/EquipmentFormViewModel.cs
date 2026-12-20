using System.ComponentModel.DataAnnotations;

namespace EquipmentMaintenanceWeb.ViewModels;

/// <summary>Form thêm, sửa thiết bị.</summary>
public class EquipmentFormViewModel : IValidatableObject
{
    public const string Electrical = "Electrical";
    public const string Mechanical = "Mechanical";

    [Required(ErrorMessage = "Hãy nhập mã.")]
    [StringLength(20, ErrorMessage = "Mã tối đa 20 ký tự.")]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "Mã chỉ gồm chữ không dấu, số và dấu gạch ngang.")]
    [Display(Name = "Mã thiết bị")]
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập tên thiết bị.")]
    [StringLength(100, ErrorMessage = "Tên thiết bị tối đa 100 ký tự.")]
    [Display(Name = "Tên thiết bị")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Hãy chọn loại thiết bị.")]
    [Display(Name = "Loại thiết bị")]
    public string AssetType { get; set; } = Electrical;

    [Required(ErrorMessage = "Hãy chọn vị trí.")]
    [Display(Name = "Vị trí")]
    public string LocationId { get; set; } = "";

    [Required(ErrorMessage = "Hãy chọn nhà cung cấp.")]
    [Display(Name = "Nhà cung cấp")]
    public string SupplierId { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập ngày lắp đặt.")]
    [Display(Name = "Ngày lắp đặt")]
    public DateOnly InstalledDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "Hãy nhập giờ vận hành.")]
    [Range(0, 1000000, ErrorMessage = "Giờ vận hành từ 0 đến 1.000.000.")]
    [Display(Name = "Giờ vận hành")]
    public int OperatingHours { get; set; }

    [Required(ErrorMessage = "Hãy nhập giờ chạy trung bình mỗi ngày.")]
    [Range(0.1, 24, ErrorMessage = "Giờ chạy trung bình từ 0.1 đến 24.")]
    [Display(Name = "Giờ chạy trung bình mỗi ngày")]
    public double AverageDailyHours { get; set; } = 8;

    [Range(0.01, 100000, ErrorMessage = "Công suất từ 0.01 đến 100.000 kW.")]
    [Display(Name = "Công suất (kW)")]
    public double? PowerRatingKw { get; set; }

    [Range(1, 1000000, ErrorMessage = "Điện áp từ 1 đến 1.000.000 V.")]
    [Display(Name = "Điện áp (V)")]
    public int? VoltageV { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Tải trọng từ 0.01 đến 1.000.000 kg.")]
    [Display(Name = "Tải trọng (kg)")]
    public double? LoadCapacityKg { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AssetType != Electrical && AssetType != Mechanical)
        {
            yield return new ValidationResult("Loại thiết bị không hợp lệ.", [nameof(AssetType)]);
        }

        if (AssetType == Electrical && PowerRatingKw is null)
        {
            yield return new ValidationResult("Hãy nhập công suất.", [nameof(PowerRatingKw)]);
        }

        if (AssetType == Electrical && VoltageV is null)
        {
            yield return new ValidationResult("Hãy nhập điện áp.", [nameof(VoltageV)]);
        }

        if (AssetType == Mechanical && LoadCapacityKg is null)
        {
            yield return new ValidationResult("Hãy nhập tải trọng.", [nameof(LoadCapacityKg)]);
        }
    }
}
