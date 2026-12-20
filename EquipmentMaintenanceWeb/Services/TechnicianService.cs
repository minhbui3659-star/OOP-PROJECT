using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenanceWeb.Services;

/// <summary>F1.1.2: thêm, sửa kỹ thuật viên (D4).</summary>
public class TechnicianService : ITechnicianService
{
    private readonly IRepository<Technician> _technicians;

    public TechnicianService(IRepository<Technician> technicians)
    {
        _technicians = technicians;
    }

    public IReadOnlyList<Technician> GetAll() => _technicians.GetAll();

    public Technician GetById(string id)
        => _technicians.GetById(id) ?? throw new DomainValidationException($"Không tìm thấy kỹ thuật viên {id}.");

    public void Create(string id, string fullName, string specialty)
        => _technicians.Add(new Technician(id, fullName, specialty));

    public void Update(string id, string fullName, string specialty)
    {
        var technician = GetById(id);
        technician.UpdateDetails(fullName, specialty);
        _technicians.Update(technician);
    }
}
