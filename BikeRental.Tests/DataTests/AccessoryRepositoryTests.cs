using System.Text.Json;
using BikeRental.Data;
using BikeRental.Data.Models;

namespace BikeRental.Tests;

public sealed class AccessoryRepositoryTests
{
    [Fact]
    public async Task Save_ShouldWriteAccessoriesToJsonFile()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            List<Accessory> accessories =
            [
                new()
                {
                    AccessoryId = 1,
                    Name = "Bottle",
                    Category = "Test",
                    Description = "Test",
                    StockCount = 10,
                    UnitPrice = 100
                }
            ];

            var repository = new AccessoryRepository(tempFile);

            // Act
            await repository.SaveAsync(accessories);

            // Assert
            Assert.True(File.Exists(tempFile));

            var json = File.ReadAllText(tempFile);

            Assert.Contains("Bottle", json);
            Assert.Contains("StockCount", json);
        }
        finally
        {
            CleanupFiles(tempFile);
        }
    }

    [Fact]
    public void GetAll_ShouldReturnAccessories_FromJsonFile()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();

        try
        {
            List<Accessory> accessories =
            [
                new()
                {
                    AccessoryId = 1,
                    Name = "Helmet",
                    Category = "Test",
                    Description = "Test",
                    StockCount = 5,
                    UnitPrice = 250
                }
            ];

            var json = JsonSerializer.Serialize(accessories);

            File.WriteAllText(tempFile, json);

            var repository = new AccessoryRepository(tempFile);

            // Act
            var result = repository.GetAll();

            // Assert
            var accessory = Assert.Single(result);

            Assert.Equal("Helmet", accessory.Name);
            Assert.Equal(5, accessory.StockCount);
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
            List<Accessory> accessories =
            [
                new()
                {
                    AccessoryId = 2,
                    Name = "Light",
                    Category = "Test",
                    Description = "Test",
                    StockCount = 8,
                    UnitPrice = 150
                }
            ];

            var repository = new AccessoryRepository(tempFile);

            // Act
            await repository.SaveAsync(accessories);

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
            List<Accessory> accessories =
            [
                new()
                {
                    AccessoryId = 3,
                    Name = "Pump",
                    Category = "Test",
                    Description = "Test",
                    StockCount = 4,
                    UnitPrice = 300
                }
            ];

            var repository = new AccessoryRepository(tempFile);

            await repository.SaveAsync(accessories);

            // Act
            var result = repository.GetAll();

            // Assert
            var accessory = Assert.Single(result);

            Assert.Equal("Pump", accessory.Name);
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