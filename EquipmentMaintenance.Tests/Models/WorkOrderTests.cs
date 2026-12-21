using System.Text.Json;
using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Repositories;

namespace EquipmentMaintenance.Tests.Models;

/// <summary>UT-02: QT-02 và 5 bất biến của lệnh.</summary>
public class WorkOrderTests
{
    [Fact]
    public void UT02_WorkOrder_Complete_FromAssigned_ThrowsInvalidStateTransitionException()
    {
        // Arrange
        var order = TestData.Corrective(status: WorkOrderStatus.Assigned);

        // Act
        var act = () => order.Complete(TestData.Today);

        // Assert
        Assert.Throws<InvalidStateTransitionException>(act);
        Assert.Equal(WorkOrderStatus.Assigned, order.Status);
        Assert.Null(order.CompletedDate);
    }

    [Fact]
    public void UT02_WorkOrder_FullPath_NewToCompleted_Succeeds()
    {
        // Arrange
        var order = TestData.Corrective();

        // Act
        order.Assign("Tech-01");
        order.Start();
        order.Complete(TestData.Today);

        // Assert
        Assert.Equal(WorkOrderStatus.Completed, order.Status);
        Assert.Equal("Tech-01", order.TechnicianId);
        Assert.Equal(TestData.Today, order.CompletedDate);
    }

    /// <summary>Mọi bước đi không có trong bảng QT-02.</summary>
    [Theory]
    [InlineData(WorkOrderStatus.New, WorkOrderStatus.InProgress)]
    [InlineData(WorkOrderStatus.New, WorkOrderStatus.Completed)]
    [InlineData(WorkOrderStatus.Assigned, WorkOrderStatus.Assigned)]
    [InlineData(WorkOrderStatus.Assigned, WorkOrderStatus.Completed)]
    [InlineData(WorkOrderStatus.InProgress, WorkOrderStatus.Assigned)]
    [InlineData(WorkOrderStatus.InProgress, WorkOrderStatus.InProgress)]
    [InlineData(WorkOrderStatus.InProgress, WorkOrderStatus.Cancelled)]
    [InlineData(WorkOrderStatus.Completed, WorkOrderStatus.Assigned)]
    [InlineData(WorkOrderStatus.Completed, WorkOrderStatus.InProgress)]
    [InlineData(WorkOrderStatus.Completed, WorkOrderStatus.Completed)]
    [InlineData(WorkOrderStatus.Completed, WorkOrderStatus.Cancelled)]
    [InlineData(WorkOrderStatus.Cancelled, WorkOrderStatus.Assigned)]
    [InlineData(WorkOrderStatus.Cancelled, WorkOrderStatus.InProgress)]
    [InlineData(WorkOrderStatus.Cancelled, WorkOrderStatus.Completed)]
    [InlineData(WorkOrderStatus.Cancelled, WorkOrderStatus.Cancelled)]
    public void UT02_WorkOrder_ForbiddenTransition_ThrowsAndKeepsState(WorkOrderStatus from, WorkOrderStatus to)
    {
        // Arrange
        var order = TestData.Preventive(status: from);
        var technicianBefore = order.TechnicianId;

        // Act
        var act = () => MoveDirectly(order, to);

        // Assert
        Assert.Throws<InvalidStateTransitionException>(act);
        Assert.Equal(from, order.Status);
        Assert.Equal(technicianBefore, order.TechnicianId);
    }

    /// <summary>Bất biến 3: hủy giữ nguyên kỹ thuật viên.</summary>
    [Theory]
    [InlineData(WorkOrderStatus.New, null)]
    [InlineData(WorkOrderStatus.Assigned, "Tech-01")]
    public void UT02_WorkOrder_Cancel_FromNewOrAssigned_KeepsTechnician(WorkOrderStatus from, string? expectedTechnician)
    {
        // Arrange
        var order = TestData.Preventive(status: from);

        // Act
        order.Cancel();

        // Assert
        Assert.Equal(WorkOrderStatus.Cancelled, order.Status);
        Assert.Equal(expectedTechnician, order.TechnicianId);
    }

    [Fact]
    public void UT02_WorkOrder_Assign_EmptyTechnician_ThrowsAndStaysNew()
    {
        // Arrange
        var order = TestData.Corrective();

        // Act
        var act = () => order.Assign(" ");

        // Assert
        Assert.Throws<DomainValidationException>(act);
        Assert.Equal(WorkOrderStatus.New, order.Status);
    }

    [Fact]
    public void UT02_WorkOrder_Complete_BeforeCreatedDate_ThrowsAndStaysInProgress()
    {
        // Arrange
        var order = TestData.Corrective(status: WorkOrderStatus.InProgress);

        // Act
        var act = () => order.Complete(TestData.Today.AddDays(-1));

        // Assert
        Assert.Throws<DomainValidationException>(act);
        Assert.Equal(WorkOrderStatus.InProgress, order.Status);
    }

    /// <summary>Bất biến 5.</summary>
    [Theory]
    [InlineData(WorkOrderStatus.New)]
    [InlineData(WorkOrderStatus.Assigned)]
    [InlineData(WorkOrderStatus.Completed)]
    [InlineData(WorkOrderStatus.Cancelled)]
    public void UT02_WorkOrder_AddUsedPart_NotInProgress_ThrowsInvalidStateTransitionException(WorkOrderStatus status)
    {
        // Arrange
        var order = TestData.Corrective(status: status);

        // Act
        var act = () => order.AddUsedPart(new SparePartUsage("SP-07", 1, 85000m));

        // Assert
        Assert.Throws<InvalidStateTransitionException>(act);
        Assert.Empty(order.UsedParts);
    }

    [Fact]
    public void UT11_WorkOrder_AddUsedPart_SamePartTwice_ThrowsAndKeepsOneLine()
    {
        // Arrange
        var order = TestData.Corrective(status: WorkOrderStatus.InProgress);
        order.AddUsedPart(new SparePartUsage("SP-07", 1, 85000m));

        // Act
        var act = () => order.AddUsedPart(new SparePartUsage("SP-07", 2, 85000m));

        // Assert
        Assert.Throws<DomainValidationException>(act);
        Assert.Single(order.UsedParts);
    }

    [Theory]
    [InlineData("", 1, 85000)]
    [InlineData("SP-07", 0, 85000)]
    [InlineData("SP-07", 1, 0)]
    public void UT11_SparePartUsage_Create_InvalidField_ThrowsDomainValidationException(string partId, int quantity, int price)
    {
        // Arrange
        decimal unitPrice = price;

        // Act
        var act = () => new SparePartUsage(partId, quantity, unitPrice);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }

    /// <summary>Bất biến 1, 2 và mã nguồn lệnh.</summary>
    [Theory]
    [InlineData("", "EQ-01", 1, "MS-01")]
    [InlineData("WO-001", "", 1, "MS-01")]
    [InlineData("WO-001", "EQ-01", -1, "MS-01")]
    [InlineData("WO-001", "EQ-01", 1, "")]
    public void UT02_WorkOrder_Create_InvalidField_ThrowsDomainValidationException(
        string id, string equipmentId, int dueInDays, string sourceId)
    {
        // Arrange
        var today = TestData.Today;
        var dueDate = today.AddDays(dueInDays);

        // Act
        var createPreventive = () => new PreventiveWorkOrder(id, equipmentId, today, dueDate, sourceId);
        var createCorrective = () => new CorrectiveWorkOrder(id, equipmentId, today, dueDate, sourceId);

        // Assert
        Assert.Throws<DomainValidationException>(createPreventive);
        Assert.Throws<DomainValidationException>(createCorrective);
    }

    /// <summary>Bất biến 3, 4, 5 khi file JSON bị sửa tay sai.</summary>
    [Theory]
    [InlineData("New", "\"Tech-01\"", "null", "[]")]
    [InlineData("Assigned", "null", "null", "[]")]
    [InlineData("InProgress", "null", "null", "[]")]
    [InlineData("Completed", "null", "\"2026-12-11\"", "[]")]
    [InlineData("Completed", "\"Tech-01\"", "null", "[]")]
    [InlineData("Assigned", "\"Tech-01\"", "\"2026-12-11\"", "[]")]
    [InlineData("Assigned", "\"Tech-01\"", "null", "[{\"SparePartId\":\"SP-07\",\"Quantity\":1,\"UnitPriceAtIssue\":85000}]")]
    public void UT02_WorkOrder_ReadJson_InconsistentState_ThrowsDomainValidationException(
        string status, string technicianId, string completedDate, string usedParts)
    {
        // Arrange
        var json = $$"""
            {
              "$type": "Corrective", "BreakdownReportId": "BR-001", "Id": "WO-001", "EquipmentId": "EQ-01",
              "TechnicianId": {{technicianId}}, "CreatedDate": "2026-12-10", "DueDate": "2026-12-12",
              "CompletedDate": {{completedDate}}, "Status": "{{status}}", "UsedParts": {{usedParts}}
            }
            """;

        // Act
        var act = () => JsonSerializer.Deserialize<WorkOrder>(json, JsonRepository<WorkOrder>.SerializerOptions);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }

    /// <summary>Gọi thẳng hàm ứng với trạng thái đích.</summary>
    private static void MoveDirectly(WorkOrder order, WorkOrderStatus to)
    {
        switch (to)
        {
            case WorkOrderStatus.Assigned:
                order.Assign("Tech-99");
                break;
            case WorkOrderStatus.InProgress:
                order.Start();
                break;
            case WorkOrderStatus.Completed:
                order.Complete(TestData.Today);
                break;
            case WorkOrderStatus.Cancelled:
                order.Cancel();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(to));
        }
    }
}
