using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Services.Strategies;

namespace EquipmentMaintenance.Tests.Patterns;

/// <summary>UT-07: Strategy, công thức QT-05.</summary>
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
}
