using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services;

/// <summary>F1.4.x (UC-06): kho phụ tùng.</summary>
public class SparePartService : ISparePartService
{
    private readonly IRepository<SparePart> _spareParts;

    public SparePartService(IRepository<SparePart> spareParts)
    {
        _spareParts = spareParts;
    }

    public IReadOnlyList<SparePart> GetAll() => _spareParts.GetAll();

    public SparePart GetById(string id)
        => _spareParts.GetById(id) ?? throw new DomainValidationException($"Không tìm thấy phụ tùng {id}.");

    public void Create(string id, string name, decimal unitPrice, int stockQuantity, int minimumStockLevel, string supplierId)
        => _spareParts.Add(new SparePart(id, name, unitPrice, stockQuantity, minimumStockLevel, supplierId));

    public void Update(string id, string name, decimal unitPrice, int minimumStockLevel, string supplierId)
    {
        var part = GetById(id);
        part.UpdateDetails(name, unitPrice, minimumStockLevel, supplierId);
        _spareParts.Update(part);
    }

    /// <summary>UC-06: nhập kho.</summary>
    public void StockIn(string id, int quantity)
    {
        var part = GetById(id);
        part.AddStock(quantity);
        _spareParts.Update(part);
    }

    /// <summary>F1.4.3: phụ tùng sắp hết.</summary>
    public IReadOnlyList<SparePart> GetLowStockParts()
        => _spareParts.GetAll().Where(p => p.IsBelowMinimum()).ToList();
}
