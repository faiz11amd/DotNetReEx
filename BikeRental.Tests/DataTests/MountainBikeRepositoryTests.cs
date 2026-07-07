using System.Text.Json;

namespace BikeRental.Tests;

public sealed class MountainBikeRepositoryTests
{
    private static MountainBike SampleBike(
        int id,
        string modelName,
        string brand = "TestBrand",
        double dailyRate = 50) =>
        new()
        {
            BikeID = id,
            ModelName = modelName,
            Brand = brand,
            GearCount = 21,
            SuspensionType = "Full",
            FrameMaterial = "Aluminum",
            DailyRate = dailyRate,
            IsAvailable = true,
            Terrain = "Mixed",
            WeightKg = 13.5
        };

    [Fact]
    public async Task Save_ShouldWriteMountainBikesToJsonFile()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            var bikes = new List<MountainBike>
            {
                SampleBike(101, "Trail Blazer", "Black", 50)
            };

            var repository = new MountainBikeRepository(tempFile, NullLogger<MountainBikeRepository>.Instance);

            // Act
            await repository.SaveAsync(bikes);

            // Assert
            Assert.True(File.Exists(tempFile));

            var json = await File.ReadAllTextAsync(tempFile);

            Assert.Multiple(
                () => Assert.Contains("Trail Blazer", json),
                () => Assert.Contains("Black", json),
                () => Assert.Contains("DailyRate", json)
            );
        }
        finally
        {
            CleanupFiles(tempFile);
        }
    }

    [Fact]
    public async Task GetAll_ShouldReturnMountainBikes_FromJsonFile()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            var bikes = new List<MountainBike>
            {
                SampleBike(102, "Rock Rider", "Red", 60)
            };

            var json = JsonSerializer.Serialize(
                bikes,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            await File.WriteAllTextAsync(tempFile, json);

            var repository = new MountainBikeRepository(tempFile, NullLogger<MountainBikeRepository>.Instance);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            var bike = Assert.Single(result);

            Assert.Multiple(
                () => Assert.Equal("Rock Rider", bike.ModelName),
                () => Assert.Equal("Red", bike.Brand),
                () => Assert.True(bike.IsAvailable)
            );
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
            var bikes = new List<MountainBike>
            {
                new()
                {
                    BikeID = 103,
                    ModelName = "Hill Master",
                    Brand = "X",
                    GearCount = 18,
                    SuspensionType = "Hardtail",
                    FrameMaterial = "Steel",
                    DailyRate = 40,
                    IsAvailable = true,
                    Terrain = "Trail",
                    WeightKg = 12
                }
            };

            var repository = new MountainBikeRepository(tempFile, NullLogger<MountainBikeRepository>.Instance);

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
            var bikes = new List<MountainBike>
            {
                new()
                {
                    BikeID = 104,
                    ModelName = "Cache Mountain",
                    Brand = "Y",
                    GearCount = 24,
                    SuspensionType = "Full",
                    FrameMaterial = "Carbon",
                    DailyRate = 55,
                    IsAvailable = true,
                    Terrain = "Alpine",
                    WeightKg = 11
                }
            };

            var repository = new MountainBikeRepository(tempFile, NullLogger<MountainBikeRepository>.Instance);

            await repository.SaveAsync(bikes);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            var bike = Assert.Single(result);

            Assert.Equal("Cache Mountain", bike.ModelName);
        }
        finally
        {
            CleanupFiles(tempFile);
        }
    }

    [Fact]
    public async Task Save_ShouldPreserveBikeAvailability()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            var bikes = new List<MountainBike>
            {
                new()
                {
                    BikeID = 105,
                    ModelName = "Peak Rider",
                    Brand = "Z",
                    GearCount = 27,
                    SuspensionType = "Full",
                    FrameMaterial = "Titanium",
                    DailyRate = 70,
                    IsAvailable = false,
                    Terrain = "Technical",
                    WeightKg = 10.5
                }
            };

            var repository = new MountainBikeRepository(tempFile, NullLogger<MountainBikeRepository>.Instance);

            // Act
            await repository.SaveAsync(bikes);

            var json = await File.ReadAllTextAsync(tempFile);

            // Assert
            Assert.Contains("false", json);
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
