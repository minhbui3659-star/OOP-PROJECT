using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Services;

namespace EquipmentMaintenance.Tests.Services;

/// <summary>UT-08: UC-03 báo hỏng.</summary>
public class BreakdownServiceTests
{
    private readonly InMemoryRepository<BreakdownReport> _reports = new();
    private readonly InMemoryRepository<EquipmentAsset> _equipments = new();
    private readonly InMemoryRepository<WorkOrder> _workOrders = new();

    private BreakdownService CreateService() => new(_reports, _equipments, _workOrders);

    /// <summary>QT-06.</summary>
    [Fact]
    public void UT08_BreakdownService_SubmitBreakdownReport_MarksBrokenAndCreatesNewCorrectiveWorkOrder()
    {
        // Arrange
        _equipments.Add(TestData.Equipment());
        var service = CreateService();

        // Act
        var result = service.SubmitBreakdownReport("EQ-01", "Tài", "Máy kêu to", BreakdownSeverity.High);

        // Assert
        Assert.Equal(EquipmentStatus.Broken, _equipments.GetById("EQ-01")!.Status);

        var report = Assert.Single(_reports.GetAll());
        Assert.Equal(result.BreakdownReportId, report.Id);

        var order = Assert.IsType<CorrectiveWorkOrder>(Assert.Single(_workOrders.GetAll()));
        Assert.Equal(result.WorkOrderId, order.Id);
        Assert.Equal(report.Id, order.BreakdownReportId);
        Assert.Equal(WorkOrderStatus.New, order.Status);
        Assert.Null(order.TechnicianId);
    }

    /// <summary>QT-01, QT-08: bị chặn thì không ghi gì.</summary>
    [Theory]
    [InlineData(EquipmentStatus.Decommissioned)]
    [InlineData(EquipmentStatus.Broken)]
    public void UT08_BreakdownService_SubmitBreakdownReport_NotActive_ThrowsAndWritesNothing(EquipmentStatus status)
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: status));
        var service = CreateService();

        // Act
        var act = () => service.SubmitBreakdownReport("EQ-01", "Tài", "Máy kêu to", BreakdownSeverity.High);

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
        Assert.Empty(_reports.GetAll());
        Assert.Empty(_workOrders.GetAll());
        Assert.Equal(status, _equipments.GetById("EQ-01")!.Status);
    }
}
