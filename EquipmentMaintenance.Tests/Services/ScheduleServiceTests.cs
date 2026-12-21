using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Options;
using EquipmentMaintenanceWeb.Services;
using EquipmentMaintenanceWeb.Services.Strategies;
using Microsoft.Extensions.Options;

namespace EquipmentMaintenance.Tests.Services;

/// <summary>UT-01, UT-06, UT-13: UC-02 và F1.2.3.</summary>
public class ScheduleServiceTests
{
    private readonly InMemoryRepository<MaintenanceSchedule> _schedules = new();
    private readonly InMemoryRepository<EquipmentAsset> _equipments = new();
    private readonly InMemoryRepository<WorkOrder> _workOrders = new();

    private ScheduleService CreateService() => new(
        _schedules, _equipments, _workOrders,
        [new CalendarDaysStrategy(), new OperatingHoursStrategy()],
        Options.Create(new MaintenanceOptions()));

    /// <summary>Mỗi lịch chỉ có một lệnh chưa xong.</summary>
    [Theory]
    [InlineData(WorkOrderStatus.New)]
    [InlineData(WorkOrderStatus.Assigned)]
    [InlineData(WorkOrderStatus.InProgress)]
    public void UT13_ScheduleService_GeneratePreventiveWorkOrder_HasUnfinishedOrder_ThrowsAndAddsNothing(WorkOrderStatus status)
    {
        // Arrange
        _equipments.Add(TestData.Equipment());
        _schedules.Add(TestData.Schedule());
        _workOrders.Add(TestData.Preventive(status: status));
        var service = CreateService();

        // Act
        var act = () => service.GeneratePreventiveWorkOrder("MS-01");

        // Assert
        Assert.Throws<DomainValidationException>(act);
        Assert.Single(_workOrders.GetAll());
    }

    [Theory]
    [InlineData(WorkOrderStatus.Completed)]
    [InlineData(WorkOrderStatus.Cancelled)]
    public void UT13_ScheduleService_GeneratePreventiveWorkOrder_PreviousOrderFinished_CreatesNextOrder(WorkOrderStatus status)
    {
        // Arrange
        _equipments.Add(TestData.Equipment());
        _schedules.Add(TestData.Schedule());
        _workOrders.Add(TestData.Preventive(status: status));
        var service = CreateService();

        // Act
        var newId = service.GeneratePreventiveWorkOrder("MS-01");

        // Assert
        Assert.Equal("WO-002", newId);
        var order = Assert.IsType<PreventiveWorkOrder>(_workOrders.GetById(newId));
        Assert.Equal("MS-01", order.ScheduleId);
        Assert.Equal(WorkOrderStatus.New, order.Status);
    }

    /// <summary>QT-01.</summary>
    [Fact]
    public void UT01_ScheduleService_CreateSchedule_DecommissionedEquipment_ThrowsAndAddsNothing()
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Decommissioned));
        var service = CreateService();

        // Act
        var act = () => service.CreateSchedule("EQ-01", ScheduleCycleType.ByDays, 90);

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
        Assert.Empty(_schedules.GetAll());
    }

    /// <summary>QT-05: hạn đầu tiên cũng tính bằng Strategy.</summary>
    [Theory]
    [InlineData(ScheduleCycleType.ByDays, 80)]
    [InlineData(ScheduleCycleType.ByOperatingHours, 10)]
    public void UT06_ScheduleService_CreateSchedule_ChoosesStrategyByCycleType(ScheduleCycleType cycleType, int expectedDays)
    {
        // Arrange
        _equipments.Add(TestData.Equipment(averageDailyHours: 8));
        var service = CreateService();

        // Act
        var id = service.CreateSchedule("EQ-01", cycleType, 80);

        // Assert
        Assert.Equal(TestData.Today.AddDays(expectedDays), _schedules.GetById(id)!.NextDueDate);
    }
}
