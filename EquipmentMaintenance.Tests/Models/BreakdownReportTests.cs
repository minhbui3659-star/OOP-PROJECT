using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenance.Tests.Models;

/// <summary>UT-08: bất biến phiếu báo hỏng.</summary>
public class BreakdownReportTests
{
    private static readonly DateTime Now = new(2026, 12, 20, 8, 0, 0);

    [Theory]
    [InlineData("", "EQ-01", "Tài", "Hỏng", BreakdownSeverity.Low)]
    [InlineData("BR-001", "", "Tài", "Hỏng", BreakdownSeverity.Low)]
    [InlineData("BR-001", "EQ-01", "", "Hỏng", BreakdownSeverity.Low)]
    [InlineData("BR-001", "EQ-01", "Tài", "", BreakdownSeverity.Low)]
    [InlineData("BR-001", "EQ-01", "Tài", "Hỏng", (BreakdownSeverity)99)]
    public void UT08_BreakdownReport_Create_InvalidField_ThrowsDomainValidationException(
        string id, string equipmentId, string reportedBy, string description, BreakdownSeverity severity)
    {
        // Arrange
        var reportedAt = Now;

        // Act
        var act = () => new BreakdownReport(id, equipmentId, reportedBy, reportedAt, description, severity, Now);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }

    [Fact]
    public void UT08_BreakdownReport_Create_ReportedInFuture_ThrowsDomainValidationException()
    {
        // Arrange
        var reportedAt = Now.AddMinutes(1);

        // Act
        var act = () => new BreakdownReport("BR-001", "EQ-01", "Tài", reportedAt, "Hỏng", BreakdownSeverity.Low, Now);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }

    [Fact]
    public void UT08_BreakdownReport_Create_DescriptionLength_500Passes501Throws()
    {
        // Arrange
        BreakdownReport Create(int length)
            => new("BR-001", "EQ-01", "Tài", Now, new string('a', length), BreakdownSeverity.Low, Now);

        // Act
        var atLimit = Create(500);
        var overLimit = () => Create(501);

        // Assert
        Assert.Equal(500, atLimit.Description.Length);
        Assert.Throws<DomainValidationException>(overLimit);
    }
}
