using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// F1.4.x: thêm, sửa phụ tùng, nhập kho (UC-06), cảnh báo tồn kho thấp.
/// </summary>
public interface ISparePartService
{
    IReadOnlyList<SparePart> GetAll();

    /// <summary>Không tìm thấy → DomainValidationException.</summary>
    SparePart GetById(string id);

    void Create(string id, string name, decimal unitPrice, int stockQuantity, int minimumStockLevel, string supplierId);

    void Update(string id, string name, decimal unitPrice, int minimumStockLevel, string supplierId);

    /// <summary>UC-06: nhập kho.</summary>
    void StockIn(string id, int quantity);

    /// <summary>F1.4.3.</summary>
    IReadOnlyList<SparePart> GetLowStockParts();
}
