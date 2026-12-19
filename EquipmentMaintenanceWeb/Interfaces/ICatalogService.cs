using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// F1.1.3: thêm, sửa vị trí và nhà cung cấp.
/// </summary>
public interface ICatalogService
{
    IReadOnlyList<Location> GetLocations();

    /// <summary>Không tìm thấy → DomainValidationException.</summary>
    Location GetLocationById(string id);

    void CreateLocation(string id, string name, string department);

    void UpdateLocation(string id, string name, string department);

    IReadOnlyList<Supplier> GetSuppliers();

    /// <summary>Không tìm thấy → DomainValidationException.</summary>
    Supplier GetSupplierById(string id);

    void CreateSupplier(string id, string name, string phoneNumber);

    void UpdateSupplier(string id, string name, string phoneNumber);
}
