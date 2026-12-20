using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services;

/// <summary>F1.1.3: thêm, sửa vị trí và nhà cung cấp.</summary>
public class CatalogService : ICatalogService
{
    private readonly IRepository<Location> _locations;
    private readonly IRepository<Supplier> _suppliers;

    public CatalogService(IRepository<Location> locations, IRepository<Supplier> suppliers)
    {
        _locations = locations;
        _suppliers = suppliers;
    }

    public IReadOnlyList<Location> GetLocations() => _locations.GetAll();

    public Location GetLocationById(string id)
        => _locations.GetById(id) ?? throw new DomainValidationException($"Không tìm thấy vị trí {id}.");

    public void CreateLocation(string id, string name, string department)
        => _locations.Add(new Location(id, name, department));

    public void UpdateLocation(string id, string name, string department)
    {
        var location = GetLocationById(id);
        location.UpdateDetails(name, department);
        _locations.Update(location);
    }

    public IReadOnlyList<Supplier> GetSuppliers() => _suppliers.GetAll();

    public Supplier GetSupplierById(string id)
        => _suppliers.GetById(id) ?? throw new DomainValidationException($"Không tìm thấy nhà cung cấp {id}.");

    public void CreateSupplier(string id, string name, string phoneNumber)
        => _suppliers.Add(new Supplier(id, name, phoneNumber));

    public void UpdateSupplier(string id, string name, string phoneNumber)
    {
        var supplier = GetSupplierById(id);
        supplier.UpdateDetails(name, phoneNumber);
        _suppliers.Update(supplier);
    }
}
