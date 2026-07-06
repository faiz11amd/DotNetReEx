using System.Text;
using System.Text.Json;
using BikeRental.Data.Models;

namespace BikeRental.Data;

// Full modern .NET 8 style
public sealed class MountainBikeRepository(string filePath) : IMountainBikeRepository
{
    private readonly string _filePath = filePath;

    // Reusable serializer options
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    // Load all mountain bikes
    public IReadOnlyList<MountainBike> GetAll()
    {
        var cachePath = $"{_filePath}.bin";

        if (JsonSidecarCache.IsFresh(cachePath, _filePath))
        {
            return JsonSidecarCache.Read<List<MountainBike>>(cachePath)
                   ?? [];
        }

        var bikes = IsolatedDataLoader.LoadMountainBikes(_filePath);

        JsonSidecarCache.Write(cachePath, bikes);

        return bikes;
    }

    // Save mountain bikes
    public void Save(IEnumerable<MountainBike> bikes)
    {
        ArgumentNullException.ThrowIfNull(bikes);

        var list = bikes is List<MountainBike> typed ? typed : bikes.ToList();

        var json = JsonSerializer.Serialize(list, _jsonOptions);

        File.WriteAllText(_filePath, json, Encoding.UTF8);

        // Refresh cache
        JsonSidecarCache.Write($"{_filePath}.bin", list);
    }
}