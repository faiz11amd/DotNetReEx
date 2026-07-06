using System.IO;
using System.Text.Json;

namespace BikeRental.Data;

/// <summary>
/// JSON sidecar cache next to source data files.
/// The legacy ".bin" suffix is preserved for backward compatibility,
/// even though the payload is UTF-8 JSON.
/// </summary>
internal static class JsonSidecarCache
{
    // Centralized serializer configuration for .NET 8
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static bool IsFresh(string cachePath, string sourcePath) =>
        File.Exists(cachePath) &&
        File.GetLastWriteTimeUtc(cachePath) >=
        File.GetLastWriteTimeUtc(sourcePath);

    public static T Read<T>(string cachePath)
    {
        var json = File.ReadAllText(cachePath);

        return JsonSerializer.Deserialize<T>(json, _jsonOptions)
               ?? throw new InvalidOperationException(
                   $"Failed to deserialize cache file: {cachePath}");
    }

    public static void Write<T>(string cachePath, T data)
    {
        var json = JsonSerializer.Serialize(data, _jsonOptions);

        File.WriteAllText(cachePath, json);
    }
}