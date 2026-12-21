using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Services;

namespace EquipmentMaintenance.Tests.Services;

/// <summary>UT-01: UC-01 thanh lý thiết bị.</summary>
public class EquipmentServiceTests
{
    private readonly InMemoryRepository<EquipmentAsset> _equipments = new(TestData.Equipment());
    private readonly InMemoryRepository<WorkOrder> _workOrders = new();

    private EquipmentService CreateService() => new(_equipments, _workOrders);

    [Theory]
    [InlineData(WorkOrderStatus.New)]
    [InlineData(WorkOrderStatus.Assigned)]
    [InlineData(WorkOrderStatus.InProgress)]
    public void UT01_EquipmentService_Decommission_HasUnfinishedOrder_ThrowsAndKeepsStatus(WorkOrderStatus status)
    {
        // Arrange
        _workOrders.Add(TestData.Preventive(status: status));
        var service = CreateService();

        // Act
        var act = () => service.Decommission("EQ-01");

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
        Assert.Equal(EquipmentStatus.Active, _equipments.GetById("EQ-01")!.Status);
    }

    [Theory]
    [InlineData(WorkOrderStatus.Completed)]
    [InlineData(WorkOrderStatus.Cancelled)]
    public void UT01_EquipmentService_Decommission_OnlyFinishedOrders_BecomesDecommissioned(WorkOrderStatus status)
    {
        // Arrange
        _workOrders.Add(TestData.Preventive(status: status));
        var service = CreateService();

        // Act
        service.Decommission("EQ-01");

        // Assert
        Assert.Equal(EquipmentStatus.Decommissioned, _equipments.GetById("EQ-01")!.Status);
    }

    [Fact]
    public void UT01_EquipmentService_Decommission_OpenOrderOfOtherEquipment_IsNotBlocked()
    {
        // Arrange
        _equipments.Add(TestData.Equipment("EQ-02"));
        _workOrders.Add(TestData.Preventive(status: WorkOrderStatus.InProgress));
        var service = CreateService();

        // Act
        service.Decommission("EQ-02");

        // Assert
        Assert.Equal(EquipmentStatus.Decommissioned, _equipments.GetById("EQ-02")!.Status);
    }
}
