using BikeRental.Data;
using BikeRental.Data.Models;
using BikeRental.Services;
using Moq;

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
    public void RentBike_ShouldReturnTrue_WhenBikeIsAvailable()
    {
        // Arrange
        List<MountainBike> bikes =
        [
            Mb(101, true)
        ];

        Mock<IMountainBikeRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(bikes);

        MountainBikeService service = new(repoMock.Object);

        // Act
        bool result = service.RentBike(101);

        // Assert
        Assert.True(result);
        Assert.False(bikes[0].IsAvailable);

        repoMock.Verify(
            r => r.Save(It.IsAny<IEnumerable<MountainBike>>()),
            Times.Once);
    }

    [Fact]
    public void RentBike_ShouldReturnFalse_WhenBikeIsNotAvailable()
    {
        // Arrange
        List<MountainBike> bikes =
        [
            Mb(101, false)
        ];

        Mock<IMountainBikeRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(bikes);

        MountainBikeService service = new(repoMock.Object);

        // Act
        bool result = service.RentBike(101);

        // Assert
        Assert.False(result);

        repoMock.Verify(
            r => r.Save(It.IsAny<IEnumerable<MountainBike>>()),
            Times.Never);
    }

    [Fact]
    public void RentBike_ShouldReturnFalse_WhenBikeDoesNotExist()
    {
        // Arrange
        List<MountainBike> bikes = [];

        Mock<IMountainBikeRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(bikes);

        MountainBikeService service = new(repoMock.Object);

        // Act
        bool result = service.RentBike(999);

        // Assert
        Assert.False(result);

        repoMock.Verify(
            r => r.Save(It.IsAny<IEnumerable<MountainBike>>()),
            Times.Never);
    }

    [Fact]
    public void ResetToDefaults_ShouldRestoreOriginalAvailability()
    {
        // Arrange
        List<MountainBike> bikes =
        [
            Mb(101, false),
            Mb(103, true)
        ];

        Mock<IMountainBikeRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(bikes);

        MountainBikeService service = new(repoMock.Object);

        // Act
        service.ResetToDefaults();

        // Assert
        Assert.True(bikes[0].IsAvailable);
        Assert.False(bikes[1].IsAvailable);

        repoMock.Verify(
            r => r.Save(It.IsAny<IEnumerable<MountainBike>>()),
            Times.Once);
    }
}
