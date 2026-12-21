using EquipmentMaintenance.Tests.Fakes;
using EquipmentMaintenanceWeb.Exceptions;
using EquipmentMaintenanceWeb.Models;

namespace EquipmentMaintenance.Tests.Models;

/// <summary>UT-03, UT-04: QT-03 và bất biến phụ tùng.</summary>
public class SparePartTests
{
    [Fact]
    public void UT03_SparePart_DeductStock_EqualToStock_StockBecomesZero()
    {
        // Arrange
        var part = TestData.Part(stock: 3);

        // Act
        part.DeductStock(3);

        // Assert
        Assert.Equal(0, part.StockQuantity);
    }

    [Fact]
    public void UT04_SparePart_DeductStock_ExceedsStockByOne_ThrowsInsufficientSparePartException()
    {
        // Arrange
        var part = TestData.Part(stock: 3);

        // Act
        var act = () => part.DeductStock(4);

        // Assert
        Assert.Throws<InsufficientSparePartException>(act);
        Assert.Equal(3, part.StockQuantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UT04_SparePart_ChangeStock_NotPositive_ThrowsAndKeepsStock(int quantity)
    {
        // Arrange
        var part = TestData.Part(stock: 3);

        // Act
        var deduct = () => part.DeductStock(quantity);
        var add = () => part.AddStock(quantity);

        // Assert
        Assert.Throws<DomainValidationException>(deduct);
        Assert.Throws<DomainValidationException>(add);
        Assert.Equal(3, part.StockQuantity);
    }

    /// <summary>F1.4.3: bằng ngưỡng 5 thì chưa cảnh báo.</summary>
    [Theory]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public void UT03_SparePart_IsBelowMinimum_AroundThreshold_ReturnsExpected(int stock, bool expected)
    {
        // Arrange
        var part = TestData.Part(stock: stock);

        // Act
        var result = part.IsBelowMinimum();

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("", "Tên", 1, 0, 0, "SUP-01")]
    [InlineData("SP-01", "", 1, 0, 0, "SUP-01")]
    [InlineData("SP-01", "Tên", 0, 0, 0, "SUP-01")]
    [InlineData("SP-01", "Tên", 1, -1, 0, "SUP-01")]
    [InlineData("SP-01", "Tên", 1, 0, -1, "SUP-01")]
    [InlineData("SP-01", "Tên", 1, 0, 0, "")]
    public void UT04_SparePart_Create_InvalidField_ThrowsDomainValidationException(
        string id, string name, int price, int stock, int minimum, string supplierId)
    {
        // Arrange
        decimal unitPrice = price;

        // Act
        var act = () => new SparePart(id, name, unitPrice, stock, minimum, supplierId);

        // Assert
        Assert.Throws<DomainValidationException>(act);
    }
}
