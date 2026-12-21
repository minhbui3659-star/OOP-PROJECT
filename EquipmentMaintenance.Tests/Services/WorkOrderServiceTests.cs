using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Interfaces;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Options;
using EquipmentMaintenanceWeb.Services;
using EquipmentMaintenanceWeb.Services.Strategies;
using Microsoft.Extensions.Options;

namespace EquipmentMaintenance.Tests.Services;

/// <summary>UT-05, UT-09, UT-11, UT-12: UC-04, UC-05 và hủy lệnh.</summary>
public class WorkOrderServiceTests
{
    private readonly InMemoryRepository<WorkOrder> _workOrders = new();
    private readonly InMemoryRepository<SparePart> _spareParts = new(TestData.Part("SP-01", 10), TestData.Part("SP-07", 3));
    private readonly InMemoryRepository<Technician> _technicians = new(
        new Technician("Tech-01", "Trần Văn Hùng", "Điện"), new Technician("Tech-02", "Lê Quang Dũng", "Cơ khí"));
    private readonly InMemoryRepository<MaintenanceSchedule> _schedules = new();
    private readonly InMemoryRepository<EquipmentAsset> _equipments = new();

    private WorkOrderService CreateService(int maxOpen = 3) => new(
        _workOrders, _spareParts, _technicians, _schedules, _equipments,
        [new CalendarDaysStrategy(), new OperatingHoursStrategy()],
        Options.Create(new MaintenanceOptions { MaxOpenWorkOrdersPerTechnician = maxOpen }));

    /// <summary>Nội dung cả 5 kho, để chứng minh không có gì bị ghi.</summary>
    private string Snapshot()
        => string.Join("\n", _workOrders.Json, _spareParts.Json, _technicians.Json, _schedules.Json, _equipments.Json);

    /// <summary>QT-04: đủ N lệnh (Assigned và InProgress) thì chặn.</summary>
    [Fact]
    public void UT05_WorkOrderService_AssignTechnician_AtLimitN_ThrowsTechnicianWorkloadExceededException()
    {
        // Arrange
        _workOrders.Add(TestData.Corrective("WO-001", WorkOrderStatus.Assigned));
        _workOrders.Add(TestData.Corrective("WO-002", WorkOrderStatus.Assigned));
        _workOrders.Add(TestData.Corrective("WO-003", WorkOrderStatus.InProgress));
        _workOrders.Add(TestData.Corrective("WO-004"));
        var service = CreateService(maxOpen: 3);

        // Act
        var act = () => service.AssignTechnician("WO-004", "Tech-01");

        // Assert
        Assert.Throws<TechnicianWorkloadExceededException>(act);
        Assert.Equal(WorkOrderStatus.New, _workOrders.GetById("WO-004")!.Status);
    }

    /// <summary>Ca N−1; lệnh đã xong, đã hủy, của người khác không tính.</summary>
    [Fact]
    public void UT05_WorkOrderService_AssignTechnician_BelowLimitN_AssignsOrder()
    {
        // Arrange
        var cancelled = TestData.Corrective("WO-004", WorkOrderStatus.Assigned);
        cancelled.Cancel();
        _workOrders.Add(TestData.Corrective("WO-001", WorkOrderStatus.Assigned));
        _workOrders.Add(TestData.Corrective("WO-002", WorkOrderStatus.InProgress));
        _workOrders.Add(TestData.Corrective("WO-003", WorkOrderStatus.Completed));
        _workOrders.Add(cancelled);
        _workOrders.Add(TestData.Corrective("WO-005", WorkOrderStatus.Assigned, "Tech-02"));
        _workOrders.Add(TestData.Corrective("WO-006"));
        var service = CreateService(maxOpen: 3);

        // Act
        service.AssignTechnician("WO-006", "Tech-01");

        // Assert
        var order = _workOrders.GetById("WO-006")!;
        Assert.Equal(WorkOrderStatus.Assigned, order.Status);
        Assert.Equal("Tech-01", order.TechnicianId);
    }

    /// <summary>N lấy từ cấu hình, không gán cứng.</summary>
    [Fact]
    public void UT05_WorkOrderService_AssignTechnician_LimitFromOptions_IsRespected()
    {
        // Arrange
        _workOrders.Add(TestData.Corrective("WO-001", WorkOrderStatus.Assigned));
        _workOrders.Add(TestData.Corrective("WO-002"));
        var service = CreateService(maxOpen: 1);

        // Act
        var act = () => service.AssignTechnician("WO-002", "Tech-01");

        // Assert
        Assert.Throws<TechnicianWorkloadExceededException>(act);
    }

    /// <summary>QT-05.</summary>
    [Theory]
    [InlineData(ScheduleCycleType.ByDays, 80)]
    [InlineData(ScheduleCycleType.ByOperatingHours, 10)]
    public void UT06_WorkOrderService_CompletePreventive_UpdatesNextDueDate(ScheduleCycleType cycleType, int expectedDays)
    {
        // Arrange
        _equipments.Add(TestData.Equipment(averageDailyHours: 8));
        _schedules.Add(TestData.Schedule(cycleType, 80));
        _workOrders.Add(TestData.Preventive(status: WorkOrderStatus.InProgress));
        var service = CreateService();

        // Act
        service.CompleteWorkOrder("WO-001", "Tech-01", []);

        // Assert
        Assert.Equal(TestData.Today.AddDays(expectedDays), _schedules.GetById("MS-01")!.NextDueDate);
        Assert.Equal(WorkOrderStatus.Completed, _workOrders.GetById("WO-001")!.Status);
    }

    /// <summary>QT-07.</summary>
    [Fact]
    public void UT09_WorkOrderService_CompleteCorrective_EquipmentReturnsToActive()
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        _workOrders.Add(TestData.Corrective(status: WorkOrderStatus.InProgress));
        var service = CreateService();

        // Act
        service.CompleteWorkOrder("WO-001", "Tech-01", []);

        // Assert
        Assert.Equal(EquipmentStatus.Active, _equipments.GetById("EQ-01")!.Status);
        var order = _workOrders.GetById("WO-001")!;
        Assert.Equal(WorkOrderStatus.Completed, order.Status);
        Assert.Equal(TestData.Today, order.CompletedDate);
    }

    /// <summary>QT-07: hủy lệnh sửa chữa coi như báo hỏng nhầm.</summary>
    [Theory]
    [InlineData(WorkOrderStatus.New)]
    [InlineData(WorkOrderStatus.Assigned)]
    public void UT09_WorkOrderService_CancelCorrective_EquipmentReturnsToActive(WorkOrderStatus status)
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        _workOrders.Add(TestData.Corrective(status: status));
        var service = CreateService();

        // Act
        service.CancelWorkOrder("WO-001");

        // Assert
        Assert.Equal(WorkOrderStatus.Cancelled, _workOrders.GetById("WO-001")!.Status);
        Assert.Equal(EquipmentStatus.Active, _equipments.GetById("EQ-01")!.Status);
    }

    /// <summary>Hủy lệnh định kỳ không đổi trạng thái thiết bị.</summary>
    [Fact]
    public void UT09_WorkOrderService_CancelPreventive_DoesNotTouchEquipment()
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        _workOrders.Add(TestData.Preventive());
        var service = CreateService();

        // Act
        service.CancelWorkOrder("WO-001");

        // Assert
        Assert.Equal(WorkOrderStatus.Cancelled, _workOrders.GetById("WO-001")!.Status);
        Assert.Equal(EquipmentStatus.Broken, _equipments.GetById("EQ-01")!.Status);
    }

    /// <summary>QT-02: đang thực hiện thì không hủy được.</summary>
    [Fact]
    public void UT09_WorkOrderService_CancelCorrective_InProgress_ThrowsAndChangesNothing()
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        _workOrders.Add(TestData.Corrective(status: WorkOrderStatus.InProgress));
        var service = CreateService();
        var before = Snapshot();

        // Act
        var act = () => service.CancelWorkOrder("WO-001");

        // Assert
        Assert.Throws<InvalidStateTransitionException>(act);
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public void UT09_WorkOrderService_CancelCorrective_EquipmentNotBroken_ThrowsAndChangesNothing()
    {
        // Arrange
        _equipments.Add(TestData.Equipment());
        _workOrders.Add(TestData.Corrective());
        var service = CreateService();
        var before = Snapshot();

        // Act
        var act = () => service.CancelWorkOrder("WO-001");

        // Assert
        Assert.Throws<InvalidEquipmentException>(act);
        Assert.Equal(before, Snapshot());
    }

    /// <summary>QT-03: từng dòng đủ hàng nhưng tổng 3 + 2 vượt kho 3.</summary>
    [Fact]
    public void UT11_WorkOrderService_Complete_DuplicateLinesSumExceedsStock_ThrowsAndChangesNothing()
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        _workOrders.Add(TestData.Corrective(status: WorkOrderStatus.InProgress));
        var service = CreateService();
        var before = Snapshot();
        UsedPartRequest[] lines = [new("SP-01", 1), new("SP-07", 3), new("SP-07", 2)];

        // Act
        var act = () => service.CompleteWorkOrder("WO-001", "Tech-01", lines);

        // Assert
        Assert.Throws<InsufficientSparePartException>(act);
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public void UT11_WorkOrderService_Complete_DuplicateLinesWithinStock_MergesIntoOneLine()
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        _workOrders.Add(TestData.Corrective(status: WorkOrderStatus.InProgress));
        var service = CreateService();
        UsedPartRequest[] lines = [new("SP-07", 1), new("SP-07", 2)];

        // Act
        service.CompleteWorkOrder("WO-001", "Tech-01", lines);

        // Assert
        var usage = Assert.Single(_workOrders.GetById("WO-001")!.UsedParts);
        Assert.Equal(3, usage.Quantity);
        Assert.Equal(85000m, usage.UnitPriceAtIssue);
        Assert.Equal(0, _spareParts.GetById("SP-07")!.StockQuantity);
        Assert.Equal(10, _spareParts.GetById("SP-01")!.StockQuantity);
    }

    /// <summary>Dòng sai không được bù trừ bằng dòng đúng.</summary>
    [Theory]
    [InlineData("SP-07", 0)]
    [InlineData("SP-07", -1)]
    [InlineData("SP-99", 1)]
    public void UT11_WorkOrderService_Complete_InvalidLine_ThrowsAndChangesNothing(string partId, int quantity)
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        _workOrders.Add(TestData.Corrective(status: WorkOrderStatus.InProgress));
        var service = CreateService();
        var before = Snapshot();
        UsedPartRequest[] lines = [new("SP-07", 2), new(partId, quantity)];

        // Act
        var act = () => service.CompleteWorkOrder("WO-001", "Tech-01", lines);

        // Assert
        Assert.Throws<DomainValidationException>(act);
        Assert.Equal(before, Snapshot());
    }

    /// <summary>UC-05 E3.</summary>
    [Fact]
    public void UT12_WorkOrderService_Complete_ByOtherTechnician_ThrowsWorkOrderAccessDeniedException()
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        _workOrders.Add(TestData.Corrective(status: WorkOrderStatus.InProgress, technicianId: "Tech-01"));
        var service = CreateService();
        var before = Snapshot();

        // Act
        var act = () => service.CompleteWorkOrder("WO-001", "Tech-02", []);

        // Assert
        Assert.Throws<WorkOrderAccessDeniedException>(act);
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public void UT12_WorkOrderService_Start_ByOtherTechnician_ThrowsAndStaysAssigned()
    {
        // Arrange
        _workOrders.Add(TestData.Corrective(status: WorkOrderStatus.Assigned, technicianId: "Tech-01"));
        var service = CreateService();

        // Act
        var act = () => service.StartWorkOrder("WO-001", "Tech-02");

        // Assert
        Assert.Throws<WorkOrderAccessDeniedException>(act);
        Assert.Equal(WorkOrderStatus.Assigned, _workOrders.GetById("WO-001")!.Status);
    }

    [Fact]
    public void UT12_WorkOrderService_Start_ByOwner_BecomesInProgress()
    {
        // Arrange
        _workOrders.Add(TestData.Corrective(status: WorkOrderStatus.Assigned, technicianId: "Tech-01"));
        var service = CreateService();

        // Act
        service.StartWorkOrder("WO-001", "Tech-01");

        // Assert
        Assert.Equal(WorkOrderStatus.InProgress, _workOrders.GetById("WO-001")!.Status);
    }

    /// <summary>QT-02, DEMO-02: lệnh của mình nhưng chưa bắt đầu.</summary>
    [Fact]
    public void UT02_WorkOrderService_Complete_OwnOrderStillAssigned_ThrowsAndChangesNothing()
    {
        // Arrange
        _equipments.Add(TestData.Equipment(status: EquipmentStatus.Broken));
        _workOrders.Add(TestData.Corrective(status: WorkOrderStatus.Assigned));
        var service = CreateService();
        var before = Snapshot();

        // Act
        var act = () => service.CompleteWorkOrder("WO-001", "Tech-01", [new UsedPartRequest("SP-07", 1)]);

        // Assert
        Assert.Throws<InvalidStateTransitionException>(act);
        Assert.Equal(before, Snapshot());
    }
}
