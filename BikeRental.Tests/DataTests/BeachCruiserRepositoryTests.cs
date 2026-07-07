using System.Xml.Linq;

namespace BikeRental.Tests;

public class BeachCruiserRepositoryTests
{
    [Fact]
    public async Task Save_ShouldCreateXmlFile()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            var bikes = new List<BeachCruiser>
            {
                new()
                {
                    BikeId = 1,
                    BikeName = "Cruiser X",
                    Color = "Blue",
                    FrameSize = "Medium",
                    PricePerDay = 25.5m,
                    Available = true,
                    Description = "Comfort bike"
                }
            };

            var repository = new BeachCruiserRepository(tempFile, NullLogger<BeachCruiserRepository>.Instance);

            // Act
            await repository.SaveAsync(bikes);

            // Assert
            Assert.True(File.Exists(tempFile));

            var xml = await File.ReadAllTextAsync(tempFile);

            Assert.Contains("Cruiser X", xml);
            Assert.Contains("Blue", xml);
            Assert.Contains("25.5", xml);
        }
        finally
        {
            CleanupFiles(tempFile);
        }
    }

    [Fact]
    public async Task Save_ShouldWriteCorrectXmlStructure()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            var bikes = new List<BeachCruiser>
            {
                new()
                {
                    BikeId = 2,
                    BikeName = "Beach Rider",
                    Color = "Red",
                    FrameSize = "Large",
                    PricePerDay = 30,
                    Available = false,
                    Description = "Premium cruiser"
                }
            };

            var repository = new BeachCruiserRepository(tempFile, NullLogger<BeachCruiserRepository>.Instance);

            // Act
            await repository.SaveAsync(bikes);

            // Assert
            var doc = XDocument.Load(tempFile);

            Assert.NotNull(doc.Root);

            var bikeElement = doc.Root!.Element("bike");

            Assert.NotNull(bikeElement);
            Assert.Equal("2", bikeElement?.Element("bike_id")?.Value);
            Assert.Equal("Beach Rider", bikeElement?.Element("bike_name")?.Value);
            Assert.Equal("false", bikeElement?.Element("available")?.Value);
        }
        finally
        {
            CleanupFiles(tempFile);
        }
    }

    [Fact]
    public async Task GetAll_ShouldReturnBeachCruisers_FromXmlFile()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            var xml =
"""
<?xml version="1.0" encoding="utf-8"?>
<beach_cruisers>
  <bike>
    <bike_id>1</bike_id>
    <bike_name>Ocean Rider</bike_name>
    <color>Black</color>
    <frame_size>Medium</frame_size>
    <price_per_day>40</price_per_day>
    <available>true</available>
    <description>Test bike</description>
  </bike>
</beach_cruisers>
""";

            await File.WriteAllTextAsync(tempFile, xml);

            var repository = new BeachCruiserRepository(tempFile, NullLogger<BeachCruiserRepository>.Instance);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            var bike = Assert.Single(result);

            Assert.Equal("Ocean Rider", bike.BikeName);
            Assert.Equal("Black", bike.Color);
            Assert.True(bike.Available);
        }
        finally
        {
            CleanupFiles(tempFile);
        }
    }

    [Fact]
    public async Task Save_ShouldCreateCacheFile()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            var bikes = new List<BeachCruiser>
            {
                new()
                {
                    BikeId = 3,
                    BikeName = "Sunny Bike",
                    Color = "Yellow",
                    FrameSize = "Small",
                    PricePerDay = 10,
                    Available = true,
                    Description = "Sunny"
                }
            };

            var repository = new BeachCruiserRepository(tempFile, NullLogger<BeachCruiserRepository>.Instance);

            // Act
            await repository.SaveAsync(bikes);

            // Assert
            Assert.True(File.Exists($"{tempFile}.bin"));
        }
        finally
        {
            CleanupFiles(tempFile);
        }
    }

    [Fact]
    public async Task GetAll_ShouldReturnData_WhenCacheExists()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            var bikes = new List<BeachCruiser>
            {
                new()
                {
                    BikeId = 4,
                    BikeName = "Cache Bike",
                    Color = "Green",
                    FrameSize = "Large",
                    PricePerDay = 20,
                    Available = true,
                    Description = "Cached"
                }
            };

            var repository = new BeachCruiserRepository(tempFile, NullLogger<BeachCruiserRepository>.Instance);

            await repository.SaveAsync(bikes);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            var bike = Assert.Single(result);

            Assert.Equal("Cache Bike", bike.BikeName);
        }
        finally
        {
            CleanupFiles(tempFile);
        }
    }

    private static void CleanupFiles(string tempFile)
    {
        if (File.Exists(tempFile))
        {
            File.Delete(tempFile);
        }

        var cacheFile = $"{tempFile}.bin";

        if (File.Exists(cacheFile))
        {
            File.Delete(cacheFile);
        }
    }
}
