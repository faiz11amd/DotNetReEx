namespace BikeRental.Tests;

public class BeachCruiserServiceTests
{
    private static BeachCruiser Cruiser(
        int bikeId,
        bool available,
        string name = "Test",
        string color = "Blue",
        string frame = "Medium",
        decimal price = 10,
        string description = "Test bike") =>
        new()
        {
            BikeId = bikeId,
            BikeName = name,
            Color = color,
            FrameSize = frame,
            PricePerDay = price,
            Available = available,
            Description = description
        };

    [Fact]
    public async Task RentBike_ShouldReturnTrue_WhenBikeIsAvailable()
    {
        // Arrange
        List<BeachCruiser> bikes =
        [
            Cruiser(1, true)
        ];

        Mock<IBeachCruiserRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(bikes);

        BeachCruiserService service = new(repoMock.Object);

        // Act
        bool result = await service.RentBikeAsync(1);

        // Assert
        Assert.True(result);
        Assert.False(bikes[0].Available);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<BeachCruiser>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RentBike_ShouldReturnFalse_WhenBikeIsNotAvailable()
    {
        // Arrange
        List<BeachCruiser> bikes =
        [
            Cruiser(1, false)
        ];

        Mock<IBeachCruiserRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(bikes);

        BeachCruiserService service = new(repoMock.Object);

        // Act
        bool result = await service.RentBikeAsync(1);

        // Assert
        Assert.False(result);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<BeachCruiser>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RentBike_ShouldReturnFalse_WhenBikeDoesNotExist()
    {
        // Arrange
        List<BeachCruiser> bikes = [];

        Mock<IBeachCruiserRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(bikes);

        BeachCruiserService service = new(repoMock.Object);

        // Act
        bool result = await service.RentBikeAsync(100);

        // Assert
        Assert.False(result);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<BeachCruiser>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ResetToDefaults_ShouldRestoreOriginalAvailability()
    {
        // Arrange
        List<BeachCruiser> bikes =
        [
            Cruiser(1, false),
            Cruiser(3, true)
        ];

        Mock<IBeachCruiserRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(bikes);

        BeachCruiserService service = new(repoMock.Object);

        // Act
        await service.ResetToDefaultsAsync();

        // Assert
        Assert.True(bikes[0].Available);
        Assert.False(bikes[1].Available);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<BeachCruiser>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
