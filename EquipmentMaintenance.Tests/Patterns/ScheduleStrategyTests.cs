using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Services.Strategies;

namespace EquipmentMaintenance.Tests.Patterns;

/// <summary>UT-07, UT-15: Strategy, công thức QT-05.</summary>
public class ScheduleStrategyTests
{
    private static readonly DateOnly CompletedDate = new(2026, 12, 1);

    /// <summary>5 giờ / 8 giờ mỗi ngày chưa tới 1 ngày.</summary>
    [Fact]
    public void UT07_OperatingHoursStrategy_CycleShorterThanOneDay_ReturnsAtLeastOneDay()
    {
        // Arrange
        var strategy = new OperatingHoursStrategy();
        var equipment = TestData.Equipment(averageDailyHours: 8);

        // Act
        var result = strategy.CalculateNextDueDate(CompletedDate, 5, equipment);

        // Assert
        Assert.Equal(CompletedDate.AddDays(1), result);
    }

    /// <summary>Làm tròn xuống để bảo trì sớm, không trễ.</summary>
    [Theory]
    [InlineData(500, 8, 62)]
    [InlineData(500, 16, 31)]
    [InlineData(48, 24, 2)]
    public void UT07_OperatingHoursStrategy_FractionalDays_RoundsDown(int cycleValue, double dailyHours, int expectedDays)
    {
        // Arrange
        var strategy = new OperatingHoursStrategy();
        var equipment = TestData.Equipment(averageDailyHours: dailyHours);

        // Act
        var result = strategy.CalculateNextDueDate(CompletedDate, cycleValue, equipment);

        // Assert
        Assert.Equal(CompletedDate.AddDays(expectedDays), result);
    }

    /// <summary>UT-15: tháng đích thiếu ngày thì lùi về cuối tháng.</summary>
    [Theory]
    [InlineData(2027, 1, 31, 3, 2027, 4, 30)]
    [InlineData(2027, 1, 31, 1, 2027, 2, 28)]
    [InlineData(2028, 1, 31, 1, 2028, 2, 29)]
    public void UT15_CalendarMonthsStrategy_MonthEnd_ClampsToLastDayOfMonth(
        int year, int month, int day, int cycleValue, int expectedYear, int expectedMonth, int expectedDay)
    {
        // Arrange
        var strategy = new CalendarMonthsStrategy();
        var equipment = TestData.Equipment();

        // Act
        var result = strategy.CalculateNextDueDate(new DateOnly(year, month, day), cycleValue, equipment);

        // Assert
        Assert.Equal(new DateOnly(expectedYear, expectedMonth, expectedDay), result);
    }

    /// <summary>UT-15: 12 tháng qua năm mới, không phụ thuộc giờ vận hành.</summary>
    [Theory]
    [InlineData(4)]
    [InlineData(20)]
    public void UT15_CalendarMonthsStrategy_TwelveMonths_IgnoresOperatingHours(double dailyHours)
    {
        // Arrange
        var strategy = new CalendarMonthsStrategy();
        var equipment = TestData.Equipment(averageDailyHours: dailyHours);

        // Act
        var result = strategy.CalculateNextDueDate(CompletedDate, 12, equipment);

        // Assert
        Assert.Equal(new DateOnly(2027, 12, 1), result);
    }
}
