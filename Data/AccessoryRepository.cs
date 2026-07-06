using System.Text;
using System.Text.Json;
using BikeRental.Data.Models;

namespace BikeRental.Data;

// Modern .NET 8 implementation
public sealed class AccessoryRepository(string filePath) : IAccessoryRepository
{
    private readonly string _filePath = filePath;

    // Centralized serializer options for consistency
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    // Load from cache if valid; otherwise reload from source
    public IReadOnlyList<Accessory> GetAll()
    {
        var cachePath = $"{_filePath}.bin";

        if (JsonSidecarCache.IsFresh(cachePath, _filePath))
        {
            return JsonSidecarCache.Read<List<Accessory>>(cachePath)
                   ?? [];
        }

        var accessories = IsolatedDataLoader.LoadAccessories(_filePath);

        JsonSidecarCache.Write(cachePath, accessories);

        return accessories;
    }

    // Save JSON data and refresh cache
    public async Task SaveAsync(IEnumerable<Accessory> accessories)
    {
        ArgumentNullException.ThrowIfNull(accessories);

        var list = accessories is List<Accessory> typed
            ? typed
            : accessories.ToList();

        var json = JsonSerializer.Serialize(list, _jsonOptions);

        await File.WriteAllTextAsync(_filePath, json, Encoding.UTF8).ConfigureAwait(false);

        JsonSidecarCache.Write($"{_filePath}.bin", list);
    }
}