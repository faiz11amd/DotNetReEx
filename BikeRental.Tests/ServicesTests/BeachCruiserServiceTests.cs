using BikeRental.Data;
using BikeRental.Data.Models;
using BikeRental.Services;
using Moq;
using Xunit;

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
    public void RentBike_ShouldReturnTrue_WhenBikeIsAvailable()
    {
        // Arrange
        List<BeachCruiser> bikes =
        [
            Cruiser(1, true)
        ];

        Mock<IBeachCruiserRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(bikes);

        BeachCruiserService service = new(repoMock.Object);

        // Act
        bool result = service.RentBike(1);

        // Assert
        Assert.True(result);
        Assert.False(bikes[0].Available);

        repoMock.Verify(
            r => r.Save(It.IsAny<IEnumerable<BeachCruiser>>()),
            Times.Once);
    }

    [Fact]
    public void RentBike_ShouldReturnFalse_WhenBikeIsNotAvailable()
    {
        // Arrange
        List<BeachCruiser> bikes =
        [
            Cruiser(1, false)
        ];

        Mock<IBeachCruiserRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(bikes);

        BeachCruiserService service = new(repoMock.Object);

        // Act
        bool result = service.RentBike(1);

        // Assert
        Assert.False(result);

        repoMock.Verify(
            r => r.Save(It.IsAny<IEnumerable<BeachCruiser>>()),
            Times.Never);
    }

    [Fact]
    public void RentBike_ShouldReturnFalse_WhenBikeDoesNotExist()
    {
        // Arrange
        List<BeachCruiser> bikes = [];

        Mock<IBeachCruiserRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(bikes);

        BeachCruiserService service = new(repoMock.Object);

        // Act
        bool result = service.RentBike(100);

        // Assert
        Assert.False(result);

        repoMock.Verify(
            r => r.Save(It.IsAny<IEnumerable<BeachCruiser>>()),
            Times.Never);
    }

    [Fact]
    public void ResetToDefaults_ShouldRestoreOriginalAvailability()
    {
        // Arrange
        List<BeachCruiser> bikes =
        [
            Cruiser(1, false),
            Cruiser(3, true)
        ];

        Mock<IBeachCruiserRepository> repoMock = new();

        repoMock
            .Setup(r => r.GetAll())
            .Returns(bikes);

        BeachCruiserService service = new(repoMock.Object);

        // Act
        service.ResetToDefaults();

        // Assert
        Assert.True(bikes[0].Available);
        Assert.False(bikes[1].Available);

        repoMock.Verify(
            r => r.Save(It.IsAny<IEnumerable<BeachCruiser>>()),
            Times.Once);
    }
}
