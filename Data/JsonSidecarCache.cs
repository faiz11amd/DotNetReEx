using System.Text.Json;

namespace BikeRental.Data;

/// <summary>
/// JSON sidecar cache next to source data files.
/// The legacy ".bin" suffix is preserved for backward compatibility,
/// even though the payload is UTF-8 JSON.
/// </summary>
internal static class JsonSidecarCache
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static bool IsFresh(string cachePath, string sourcePath) =>
        File.Exists(cachePath) &&
        File.GetLastWriteTimeUtc(cachePath) >=
        File.GetLastWriteTimeUtc(sourcePath);

    public static async Task<T> ReadAsync<T>(string cachePath, CancellationToken cancellationToken = default)
    {
        await using var stream = File.OpenRead(cachePath);

        return await JsonSerializer.DeserializeAsync<T>(stream, Options, cancellationToken).ConfigureAwait(false)
               ?? throw new InvalidOperationException($"Failed to deserialize cache file: {cachePath}");
    }

    public static async Task WriteAsync<T>(string cachePath, T data, CancellationToken cancellationToken = default)
    {
        await using var stream = File.Create(cachePath);

        await JsonSerializer.SerializeAsync(stream, data, Options, cancellationToken).ConfigureAwait(false);
    }
}
