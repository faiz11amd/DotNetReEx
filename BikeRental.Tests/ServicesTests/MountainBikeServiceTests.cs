namespace BikeRental.Tests;

public class MountainBikeServiceTests
{
    private static MountainBike Mb(int bikeId, bool isAvailable) =>
        new()
        {
            BikeID = bikeId,
            ModelName = "Test",
            Brand = "Test",
            GearCount = 1,
            SuspensionType = "Hardtail",
            FrameMaterial = "Aluminum",
            DailyRate = 1,
            IsAvailable = isAvailable,
            Terrain = "Trail",
            WeightKg = 1
        };

    [Fact]
    public async Task RentBike_ShouldReturnTrue_WhenBikeIsAvailable()
    {
        // Arrange
        List<MountainBike> bikes =
        [
            Mb(101, true)
        ];

        Mock<IMountainBikeRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(bikes);

        MountainBikeService service = new(repoMock.Object);

        // Act
        bool result = await service.RentBikeAsync(101);

        // Assert
        Assert.True(result);
        Assert.False(bikes[0].IsAvailable);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<MountainBike>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RentBike_ShouldReturnFalse_WhenBikeIsNotAvailable()
    {
        // Arrange
        List<MountainBike> bikes =
        [
            Mb(101, false)
        ];

        Mock<IMountainBikeRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(bikes);

        MountainBikeService service = new(repoMock.Object);

        // Act
        bool result = await service.RentBikeAsync(101);

        // Assert
        Assert.False(result);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<MountainBike>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RentBike_ShouldReturnFalse_WhenBikeDoesNotExist()
    {
        // Arrange
        List<MountainBike> bikes = [];

        Mock<IMountainBikeRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(bikes);

        MountainBikeService service = new(repoMock.Object);

        // Act
        bool result = await service.RentBikeAsync(999);

        // Assert
        Assert.False(result);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<MountainBike>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ResetToDefaults_ShouldRestoreOriginalAvailability()
    {
        // Arrange
        List<MountainBike> bikes =
        [
            Mb(101, false),
            Mb(103, true)
        ];

        Mock<IMountainBikeRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(bikes);

        MountainBikeService service = new(repoMock.Object);

        // Act
        await service.ResetToDefaultsAsync();

        // Assert
        Assert.True(bikes[0].IsAvailable);
        Assert.False(bikes[1].IsAvailable);

        repoMock.Verify(
            r => r.SaveAsync(It.IsAny<IEnumerable<MountainBike>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
