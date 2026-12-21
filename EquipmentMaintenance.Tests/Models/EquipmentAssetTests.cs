using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenance.Tests.Models;

/// <summary>UT-01, UT-10 và bất biến của thiết bị.</summary>
public class EquipmentAssetTests
{
    /// <summary>QT-01.</summary>
    [Fact]
    public void UT01_EquipmentAsset_EnsureMaintainable_Decommissioned_ThrowsInvalidEquipmentException()
    {
        // Arrange
        var equipment = TestData.Equipment(status: EquipmentStatus.Decommissioned);

        // Act
        var act = () => equipment.EnsureMaintainable();

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
    }

    [Theory]
    [InlineData(EquipmentStatus.Active)]
    [InlineData(EquipmentStatus.Broken)]
    public void UT01_EquipmentAsset_EnsureMaintainable_NotDecommissioned_DoesNotThrow(EquipmentStatus status)
    {
        // Arrange
        var equipment = TestData.Equipment(status: status);

        // Act
        var exception = Record.Exception(() => equipment.EnsureMaintainable());

        // Assert
        Assert.Null(exception);
    }

    /// <summary>QT-08.</summary>
    [Fact]
    public void UT10_EquipmentAsset_EnsureCanReportBreakdown_Broken_ThrowsInvalidEquipmentException()
    {
        // Arrange
        var equipment = TestData.Equipment(status: EquipmentStatus.Broken);

        // Act
        var act = () => equipment.EnsureCanReportBreakdown();

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
    }

    [Fact]
    public void UT10_EquipmentAsset_EnsureCanReportBreakdown_Active_DoesNotThrow()
    {
        // Arrange
        var equipment = TestData.Equipment();

        // Act
        var exception = Record.Exception(() => equipment.EnsureCanReportBreakdown());

        // Assert
        Assert.Null(exception);
    }

    /// <summary>QT-06: chỉ Active sang Broken.</summary>
    [Theory]
    [InlineData(EquipmentStatus.Broken)]
    [InlineData(EquipmentStatus.Decommissioned)]
    public void UT08_EquipmentAsset_MarkAsBroken_NotActive_ThrowsAndKeepsStatus(EquipmentStatus status)
    {
        // Arrange
        var equipment = TestData.Equipment(status: status);

        // Act
        var act = () => equipment.MarkAsBroken();

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
        Assert.Equal(status, equipment.Status);
    }

    /// <summary>QT-07: chỉ Broken về Active.</summary>
    [Theory]
    [InlineData(EquipmentStatus.Active)]
    [InlineData(EquipmentStatus.Decommissioned)]
    public void UT09_EquipmentAsset_MarkAsActive_NotBroken_ThrowsAndKeepsStatus(EquipmentStatus status)
    {
        // Arrange
        var equipment = TestData.Equipment(status: status);

        // Act
        var act = () => equipment.MarkAsActive();

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
        Assert.Equal(status, equipment.Status);
    }

    [Fact]
    public void UT01_EquipmentAsset_Decommission_AlreadyDecommissioned_ThrowsInvalidEquipmentException()
    {
        // Arrange
        var equipment = TestData.Equipment(status: EquipmentStatus.Decommissioned);

        // Act
        var act = () => equipment.Decommission();

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
    }

    [Theory]
    [InlineData("", "Tên", "LOC-01", "SUP-01", 0, 8)]
    [InlineData("EQ-01", " ", "LOC-01", "SUP-01", 0, 8)]
    [InlineData("EQ-01", "Tên", "", "SUP-01", 0, 8)]
    [InlineData("EQ-01", "Tên", "LOC-01", "", 0, 8)]
    [InlineData("EQ-01", "Tên", "LOC-01", "SUP-01", -1, 8)]
    [InlineData("EQ-01", "Tên", "LOC-01", "SUP-01", 0, 0)]
    [InlineData("EQ-01", "Tên", "LOC-01", "SUP-01", 0, 24.1)]
    public void UT01_EquipmentAsset_Create_InvalidCommonField_ThrowsDomainValidationException(
        string id, string name, string locationId, string supplierId, int operatingHours, double averageDailyHours)
    {
        // Arrange
        var today = TestData.Today;

        // Act
        var act = () => new MechanicalEquipment(
            id, name, locationId, supplierId, today, operatingHours, averageDailyHours, 1000, today);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }

    [Theory]
    [InlineData(0, 380)]
    [InlineData(22, 0)]
    public void UT01_ElectricalEquipment_Create_InvalidSpecs_ThrowsDomainValidationException(double power, int voltage)
    {
        // Arrange
        var today = TestData.Today;

        // Act
        var act = () => new ElectricalEquipment("EQ-01", "Tên", "LOC-01", "SUP-01", today, 0, 8, power, voltage, today);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }

    [Fact]
    public void UT01_MechanicalEquipment_Create_ZeroLoadCapacity_ThrowsDomainValidationException()
    {
        // Arrange
        var today = TestData.Today;

        // Act
        var act = () => new MechanicalEquipment("EQ-01", "Tên", "LOC-01", "SUP-01", today, 0, 8, 0, today);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }

    [Fact]
    public void UT01_EquipmentAsset_Create_InstalledDateInFuture_ThrowsDomainValidationException()
    {
        // Arrange
        var today = TestData.Today;

        // Act
        var act = () => new MechanicalEquipment(
            "EQ-01", "Tên", "LOC-01", "SUP-01", today.AddDays(1), 0, 8, 1000, today);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }

    [Fact]
    public void UT01_EquipmentAsset_UpdateOperatingHours_Decrease_ThrowsAndKeepsHours()
    {
        // Arrange
        var equipment = TestData.Equipment();

        // Act
        var act = () => equipment.UpdateOperatingHours(999);

        // Assert
        Assert.Throws<DomainValidationException>(act);
        Assert.Equal(1000, equipment.OperatingHours);
    }
}
