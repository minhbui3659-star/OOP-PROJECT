using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Options;
using EquipmentMaintenanceWeb.Repositories;
using Microsoft.Extensions.Options;

namespace EquipmentMaintenance.Tests.Repositories;

/// <summary>UT-14: đọc ghi file JSON thật trong thư mục tạm.</summary>
public sealed class JsonRepositoryTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("EquipmentMaintenance_").FullName;

    /// <summary>Dọn thư mục tạm sau mỗi test.</summary>
    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private JsonRepository<T> CreateRepository<T>() where T : class, IEntity
        => new(Options.Create(new MaintenanceOptions { DataDirectory = _directory }));

    /// <summary>Ghi bằng một kho, đọc lại bằng kho khác.</summary>
    [Fact]
    public void UT14_JsonRepository_SaveAndReload_PreservesDerivedTypesAndUsedParts()
    {
        // Arrange
        var corrective = TestData.Corrective("WO-001", WorkOrderStatus.InProgress);
        corrective.AddUsedPart(new SparePartUsage("SP-07", 2, 85000m));
        corrective.AddUsedPart(new SparePartUsage("SP-01", 1, 120000m));
        corrective.Complete(TestData.Today);
        var writer = CreateRepository<WorkOrder>();

        // Act
        writer.Add(corrective);
        writer.Add(TestData.Preventive("WO-002"));
        var reloaded = CreateRepository<WorkOrder>().GetAll();

        // Assert
        Assert.Equal(2, reloaded.Count);

        var first = Assert.IsType<CorrectiveWorkOrder>(reloaded[0]);
        Assert.Equal("BR-001", first.BreakdownReportId);
        Assert.Equal("Tech-01", first.TechnicianId);
        Assert.Equal(WorkOrderStatus.Completed, first.Status);
        Assert.Equal(TestData.Today, first.CompletedDate);
        Assert.Equal(["SP-07", "SP-01"], first.UsedParts.Select(p => p.SparePartId));
        Assert.Equal(290000m, first.GetTotalPartsCost());

        var second = Assert.IsType<PreventiveWorkOrder>(reloaded[1]);
        Assert.Equal("MS-01", second.ScheduleId);
        Assert.Equal(WorkOrderStatus.New, second.Status);
        Assert.Empty(second.UsedParts);
    }

    [Fact]
    public void UT14_JsonRepository_SaveAndReload_PreservesEquipmentTypesAndStatus()
    {
        // Arrange
        var today = TestData.Today;
        var mechanical = new MechanicalEquipment("EQ-02", "Cầu trục", "LOC-01", "SUP-04", today, 100, 7.5, 5000, today);
        var writer = CreateRepository<EquipmentAsset>();

        // Act
        writer.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        writer.Add(mechanical);
        var reloaded = CreateRepository<EquipmentAsset>().GetAll();

        // Assert
        var electrical = Assert.IsType<ElectricalEquipment>(reloaded[0]);
        Assert.Equal(EquipmentStatus.Broken, electrical.Status);
        Assert.Equal(22, electrical.PowerRatingKw);
        Assert.Equal(380, electrical.VoltageV);

        var reloadedMechanical = Assert.IsType<MechanicalEquipment>(reloaded[1]);
        Assert.Equal(5000, reloadedMechanical.LoadCapacityKg);
        Assert.Equal(7.5, reloadedMechanical.AverageDailyHours);
    }

    /// <summary>File có $type, tiếng Việt đọc được, không còn file .tmp.</summary>
    [Fact]
    public void UT14_JsonRepository_Add_WritesTypeDiscriminatorAndReadableVietnamese()
    {
        // Arrange
        var repository = CreateRepository<EquipmentAsset>();

        // Act
        repository.Add(TestData.Equipment());

        // Assert
        var file = Assert.Single(Directory.GetFiles(_directory));
        Assert.Equal("EquipmentAssets.json", Path.GetFileName(file));
        var content = File.ReadAllText(file);
        Assert.Contains("\"$type\": \"Electrical\"", content);
        Assert.Contains("Máy nén khí", content);
    }

    /// <summary>Kho thật và kho giả phải cư xử giống nhau.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UT14_Repository_InvalidId_ThrowsDomainValidationException(bool useJsonFile)
    {
        // Arrange
        var repository = CreateSparePartRepository(useJsonFile);
        repository.Add(TestData.Part("SP-01"));

        // Act
        var addDuplicate = () => repository.Add(TestData.Part("SP-01"));
        var updateMissing = () => repository.Update(TestData.Part("SP-99"));
        var deleteMissing = () => repository.Delete("SP-99");

        // Assert
        Assert.Throws<DomainValidationException>(addDuplicate);
        Assert.Throws<DomainValidationException>(updateMissing);
        Assert.Throws<DomainValidationException>(deleteMissing);
        Assert.Single(repository.GetAll());
    }

    /// <summary>Không có cache: sửa mà không Update thì không lưu.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UT14_Repository_ChangeWithoutUpdate_IsNotSaved(bool useJsonFile)
    {
        // Arrange
        var repository = CreateSparePartRepository(useJsonFile);
        repository.Add(TestData.Part("SP-01", 10));

        // Act
        repository.GetById("SP-01")!.DeductStock(4);

        // Assert
        Assert.Equal(10, repository.GetById("SP-01")!.StockQuantity);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UT14_Repository_UpdateThenDelete_IsSaved(bool useJsonFile)
    {
        // Arrange
        var repository = CreateSparePartRepository(useJsonFile);
        repository.Add(TestData.Part("SP-01", 10));
        repository.Add(TestData.Part("SP-02", 10));

        // Act
        repository.Update(TestData.Part("SP-01", 6));
        repository.Delete("SP-02");

        // Assert
        var remaining = Assert.Single(repository.GetAll());
        Assert.Equal("SP-01", remaining.Id);
        Assert.Equal(6, remaining.StockQuantity);
    }

    /// <summary>Constructor JSON gọi Validate() nên file sửa sai bị chặn.</summary>
    [Fact]
    public void UT14_JsonRepository_GetAll_HandEditedInvalidCatalog_ThrowsDomainValidationException()
    {
        // Arrange
        WriteFile("Technicians.json", """[{ "Id": "Tech-01", "FullName": "", "Specialty": "Điện" }]""");
        WriteFile("Locations.json", """[{ "Id": "", "Name": "Khu A", "Department": "Xưởng" }]""");
        WriteFile("Suppliers.json", """[{ "Id": "SUP-01", "Name": "", "PhoneNumber": "0243" }]""");

        // Act
        var readTechnicians = () => CreateRepository<Technician>().GetAll();
        var readLocations = () => CreateRepository<Location>().GetAll();
        var readSuppliers = () => CreateRepository<Supplier>().GetAll();

        // Assert
        Assert.Throws<DomainValidationException>(readTechnicians);
        Assert.Throws<DomainValidationException>(readLocations);
        Assert.Throws<DomainValidationException>(readSuppliers);
    }

    private IRepository<SparePart> CreateSparePartRepository(bool useJsonFile)
        => useJsonFile ? CreateRepository<SparePart>() : new InMemoryRepository<SparePart>();

    private void WriteFile(string name, string content) => File.WriteAllText(Path.Combine(_directory, name), content);
}
