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

    private static AccessoryService CreateService(IAccessoryRepository repo) =>
        new(repo, NullLogger<AccessoryService>.Instance);

    [Fact]
    public async Task GetAll_ShouldReturnAllAccessories()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, "Bottle"),
            A(2, "Helmet")
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(accessories);

        var service = CreateService(repoMock.Object);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task ResetToDefaults_ShouldRestoreDefaultStock()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, stock: 0),
            A(2, stock: 0)
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(accessories);

        repoMock
            .Setup(r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = CreateService(repoMock.Object);

        // Act
        await service.ResetToDefaultsAsync();

        // Assert
        Assert.Equal(15, accessories[0].StockCount);
        Assert.Equal(8, accessories[1].StockCount);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetCompatibleWith_ShouldReturnMatchingAccessories()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, "Bottle", compatible: ["all"]),
            A(2, "Mountain Grip", compatible: ["mountain"])
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(accessories);

        var service = CreateService(repoMock.Object);

        // Act
        var result = await service.GetCompatibleWithAsync("mountain");

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task ProcessOrder_ShouldFail_WhenNoItemsSelected()
    {
        // Arrange
        Mock<IAccessoryRepository> repoMock = new();

        var service = CreateService(repoMock.Object);

        // Act
        var result = await service.ProcessOrderAsync(new Dictionary<int, int>());

        // Assert
        Assert.False(result.Success);
        Assert.Equal("No items selected.", result.Message);
    }

    [Fact]
    public async Task ProcessOrder_ShouldFail_WhenAccessoryDoesNotExist()
    {
        // Arrange
        List<Accessory> accessories = [];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(accessories);

        var service = CreateService(repoMock.Object);

        Dictionary<int, int> quantities =
            new()
            {
                { 99, 1 }
            };

        // Act
        var result = await service.ProcessOrderAsync(quantities);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("does not exist", result.Message);
    }

    [Fact]
    public async Task ProcessOrder_ShouldApplyBundleDiscount()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, "Bottle", stock: 10, unitPrice: 100),
            A(3, "Light", stock: 10, unitPrice: 200)
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(accessories);

        repoMock
            .Setup(r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = CreateService(repoMock.Object);

        Dictionary<int, int> quantities =
            new()
            {
                { 1, 1 },
                { 3, 1 }
            };

        // Act
        var result = await service.ProcessOrderAsync(quantities);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.BundleDiscountApplied);
        Assert.Equal(30, result.DiscountAmount);
        Assert.Equal(270, result.TotalPrice);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ProcessOrder_ShouldReduceStock_WhenOrderSuccessful()
    {
        // Arrange
        List<Accessory> accessories =
        [
            A(1, "Bottle", stock: 10, unitPrice: 50)
        ];

        Mock<IAccessoryRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(accessories);

        repoMock
            .Setup(r => r.SaveAsync(It.IsAny<IEnumerable<Accessory>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = CreateService(repoMock.Object);

        Dictionary<int, int> quantities =
            new()
            {
                { 1, 2 }
            };

        // Act
        var result = await service.ProcessOrderAsync(quantities);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(8, accessories[0].StockCount);
    }
}
