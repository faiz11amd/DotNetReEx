using BikeRental.Data;
using BikeRental.Data.Models;
using BikeRental.Services;
using Moq;
using Xunit;

namespace BikeRental.Tests;

public class AccessoryServiceTests
{
    private static Accessory A(
        int id,
        string name = "Item",
        int stock = 0,
        double unitPrice = 0,
        string[]? compatible = null,
        string category = "Cat",
        string description = "Desc") =>
        new()
        {
            AccessoryId = id,
            Name = name,
            Category = category,
            Description = description,
            StockCount = stock,
            UnitPrice = unitPrice,
            CompatibleWith = compatible ?? []
        };

    [Fact]
    public void GetAll_ShouldReturnAllAccessories()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, "Bottle"),
            A(2, "Helmet")
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(accessories);

        AccessoryService service = new(repoMock.Object);

        // Act
        var result = service.GetAll();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void ResetToDefaults_ShouldRestoreDefaultStock()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, stock: 0),
            A(2, stock: 0)
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(accessories);

        repoMock
            .Setup(r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>()))
            .Returns(Task.CompletedTask);

        AccessoryService service = new(repoMock.Object);

        // Act
        service.ResetToDefaults();

        // Assert
        Assert.Equal(15, accessories[0].StockCount);
        Assert.Equal(8, accessories[1].StockCount);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>()),
            Times.Once);
    }

    [Fact]
    public void GetCompatibleWith_ShouldReturnMatchingAccessories()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, "Bottle", compatible: ["all"]),
            A(2, "Mountain Grip", compatible: ["mountain"])
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(accessories);

        AccessoryService service = new(repoMock.Object);

        // Act
        var result = service.GetCompatibleWith("mountain");

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void ProcessOrder_ShouldFail_WhenNoItemsSelected()
    {
        // Arrange
        Mock<IAccessoryRepository> repoMock = new();

        AccessoryService service = new(repoMock.Object);

        // Act
        var result = service.ProcessOrder(new Dictionary<int, int>());

        // Assert
        Assert.False(result.Success);
        Assert.Equal("No items selected.", result.Message);
    }

    [Fact]
    public void ProcessOrder_ShouldFail_WhenAccessoryDoesNotExist()
    {
        // Arrange
        List<Accessory> accessories = [];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(accessories);

        AccessoryService service = new(repoMock.Object);

        Dictionary<int, int> quantities =
            new()
            {
                { 99, 1 }
            };

        // Act
        var result = service.ProcessOrder(quantities);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("does not exist", result.Message);
    }

    [Fact]
    public void ProcessOrder_ShouldApplyBundleDiscount()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, "Bottle", stock: 10, unitPrice: 100),
            A(3, "Light", stock: 10, unitPrice: 200)
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(accessories);

        repoMock
            .Setup(r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>()))
            .Returns(Task.CompletedTask);

        AccessoryService service = new(repoMock.Object);

        Dictionary<int, int> quantities =
            new()
            {
                { 1, 1 },
                { 3, 1 }
            };

        // Act
        var result = service.ProcessOrder(quantities);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.BundleDiscountApplied);
        Assert.Equal(30, result.DiscountAmount);
        Assert.Equal(270, result.TotalPrice);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>()),
            Times.Once);
    }

    [Fact]
    public void ProcessOrder_ShouldReduceStock_WhenOrderSuccessful()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, "Bottle", stock: 10, unitPrice: 50)
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(accessories);

        repoMock
            .Setup(r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>()))
            .Returns(Task.CompletedTask);

        AccessoryService service = new(repoMock.Object);

        Dictionary<int, int> quantities =
            new()
            {
                { 1, 2 }
            };

        // Act
        var result = service.ProcessOrder(quantities);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(8, accessories[0].StockCount);
    }
}
