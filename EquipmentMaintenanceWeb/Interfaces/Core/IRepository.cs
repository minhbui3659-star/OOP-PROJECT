namespace EquipmentMaintenanceWeb.Interfaces;

/// <summary>Kho dữ liệu D1..D6.</summary>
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
