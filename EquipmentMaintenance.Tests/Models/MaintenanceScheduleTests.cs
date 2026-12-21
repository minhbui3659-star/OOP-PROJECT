using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Enums;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;
using EquipmentMaintenanceWeb.Services.Strategies;

namespace EquipmentMaintenance.Tests.Models;

/// <summary>UT-06: QT-05, lịch là Context của Strategy.</summary>
public class MaintenanceScheduleTests
{
    /// <summary>Cùng giá trị chu kỳ 80, máy chạy 8 giờ/ngày.</summary>
    [Fact]
    public void UT06_MaintenanceSchedule_UpdateNextDueDate_CalendarDaysVsOperatingHours_ReturnsDifferentDates()
    {
        // Arrange
        var completedDate = new DateOnly(2026, 12, 1);
        var equipment = TestData.Equipment(averageDailyHours: 8);
        var byDays = TestData.Schedule(ScheduleCycleType.ByDays, 80);
        var byHours = TestData.Schedule(ScheduleCycleType.ByOperatingHours, 80);

        // Act
        byDays.UpdateNextDueDate(new CalendarDaysStrategy(), completedDate, equipment);
        byHours.UpdateNextDueDate(new OperatingHoursStrategy(), completedDate, equipment);

        // Assert
        Assert.Equal(new DateOnly(2027, 2, 19), byDays.NextDueDate);
        Assert.Equal(new DateOnly(2026, 12, 11), byHours.NextDueDate);
    }

    [Fact]
    public void UT06_MaintenanceSchedule_UpdateNextDueDate_WrongStrategy_ThrowsAndKeepsDate()
    {
        // Arrange
        var schedule = TestData.Schedule(ScheduleCycleType.ByDays);

        // Act
        var act = () => schedule.UpdateNextDueDate(new OperatingHoursStrategy(), TestData.Today, TestData.Equipment());

        // Assert
        Assert.Throws<DomainValidationException>(act);
        Assert.Equal(TestData.Today, schedule.NextDueDate);
    }

    [Fact]
    public void UT06_MaintenanceSchedule_UpdateNextDueDate_OtherEquipment_ThrowsAndKeepsDate()
    {
        // Arrange
        var schedule = TestData.Schedule();

        // Act
        var act = () => schedule.UpdateNextDueDate(new CalendarDaysStrategy(), TestData.Today, TestData.Equipment("EQ-02"));

        // Assert
        Assert.Throws<DomainValidationException>(act);
        Assert.Equal(TestData.Today, schedule.NextDueDate);
    }

    /// <summary>F1.2.2: đúng ngày thứ 7 vẫn tính là đến hạn.</summary>
    [Theory]
    [InlineData(-1, true)]
    [InlineData(7, true)]
    [InlineData(8, false)]
    public void UT06_MaintenanceSchedule_IsDue_AroundSevenDays_ReturnsExpected(int dueInDays, bool expected)
    {
        // Arrange
        var schedule = TestData.Schedule(nextDueDate: TestData.Today.AddDays(dueInDays));

        // Act
        var result = schedule.IsDue(TestData.Today, 7);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("", "EQ-01", ScheduleCycleType.ByDays, 90)]
    [InlineData("MS-01", "", ScheduleCycleType.ByDays, 90)]
    [InlineData("MS-01", "EQ-01", ScheduleCycleType.ByDays, 0)]
    [InlineData("MS-01", "EQ-01", (ScheduleCycleType)99, 90)]
    public void UT06_MaintenanceSchedule_Create_InvalidField_ThrowsDomainValidationException(
        string id, string equipmentId, ScheduleCycleType cycleType, int cycleValue)
    {
        // Arrange
        var nextDueDate = TestData.Today;

        // Act
        var act = () => new MaintenanceSchedule(id, equipmentId, cycleType, cycleValue, nextDueDate);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }
}
