using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Services.Factories;

namespace EquipmentMaintenance.Tests.Patterns;

/// <summary>UT-13: Factory Method.</summary>
public class WorkOrderCreatorTests
{
    private static readonly DateOnly Today = TestData.Today;

    [Fact]
    public void UT13_WorkOrderCreator_CreatesCorrectProductAndDueDate()
    {
        // Arrange
        var equipment = TestData.Equipment();
        WorkOrderCreator preventiveCreator =
            new PreventiveWorkOrderCreator(TestData.Schedule(nextDueDate: Today.AddDays(5)));
        WorkOrderCreator correctiveCreator =
            new CorrectiveWorkOrderCreator(TestData.Report(BreakdownSeverity.Critical));

        // Act
        var first = preventiveCreator.Create("WO-001", equipment, Today);
        var second = correctiveCreator.Create("WO-002", equipment, Today);

        // Assert
        var preventive = Assert.IsType<PreventiveWorkOrder>(first);
        Assert.Equal("MS-01", preventive.ScheduleId);
        Assert.Equal(Today.AddDays(5), preventive.DueDate);
        Assert.Equal(WorkOrderStatus.New, preventive.Status);

        var corrective = Assert.IsType<CorrectiveWorkOrder>(second);
        Assert.Equal("BR-001", corrective.BreakdownReportId);
        Assert.Equal(Today.AddDays(1), corrective.DueDate);
        Assert.Equal(WorkOrderStatus.New, corrective.Status);
    }

    [Fact]
    public void UT13_PreventiveWorkOrderCreator_Create_OverdueSchedule_DueDateIsToday()
    {
        // Arrange
        var creator = new PreventiveWorkOrderCreator(TestData.Schedule(nextDueDate: Today.AddDays(-6)));

        // Act
        var order = creator.Create("WO-001", TestData.Equipment(), Today);

        // Assert
        Assert.Equal(Today, order.DueDate);
    }

    [Theory]
    [InlineData(BreakdownSeverity.High, 2)]
    [InlineData(BreakdownSeverity.Medium, 3)]
    [InlineData(BreakdownSeverity.Low, 7)]
    public void UT13_CorrectiveWorkOrderCreator_Create_BySeverity_DueDateMatches(BreakdownSeverity severity, int expectedDays)
    {
        // Arrange
        var creator = new CorrectiveWorkOrderCreator(TestData.Report(severity));

        // Act
        var order = creator.Create("WO-001", TestData.Equipment(), Today);

        // Assert
        Assert.Equal(Today.AddDays(expectedDays), order.DueDate);
    }

    /// <summary>QT-01 nằm trong hàm Create của lớp cha.</summary>
    [Fact]
    public void UT13_WorkOrderCreator_Create_DecommissionedEquipment_ThrowsInvalidEquipmentException()
    {
        // Arrange
        var equipment = TestData.Equipment(status: EquipmentStatus.Decommissioned);
        var creator = new PreventiveWorkOrderCreator(TestData.Schedule());

        // Act
        var act = () => creator.Create("WO-001", equipment, Today);

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
    }
}
