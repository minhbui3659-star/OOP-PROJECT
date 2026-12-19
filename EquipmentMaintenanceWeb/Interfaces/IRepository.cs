namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>
/// Hợp đồng truy cập kho dữ liệu D1..D6. Khai báo ở Tầng 3 (DIP):
/// Tầng 4 (JsonRepository&lt;T&gt;) thực thi interface này và phụ thuộc ngược lên Tầng 3.
/// </summary>
public interface IRepository<T> where T : class, IEntity
{
    IReadOnlyList<T> GetAll();

    T? GetById(string id);

    /// <summary>Trùng Id → DomainValidationException.</summary>
    void Add(T entity);

    /// <summary>Không tìm thấy → DomainValidationException.</summary>
    void Update(T entity);

    void Delete(string id);
}
