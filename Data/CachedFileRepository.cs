using System.Text.Json;

namespace BikeRental.Data;

/// <summary>
/// Shared read-through JSON cache orchestration for the flat-file repositories.
/// Each repository supplies how to load from its own source format (XML or JSON)
/// and how to persist back to it; this type owns the cache-freshness check,
/// stale/corrupt-cache recovery, and cache-file writes so that logic isn't
/// duplicated across repositories.
/// </summary>
internal static class CachedFileRepository
{
    public static async Task<IReadOnlyList<T>> GetAllAsync<T>(
        string filePath,
        Func<string, CancellationToken, Task<List<T>>> loadFromSourceAsync,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var cachePath = $"{filePath}.bin";

        if (JsonSidecarCache.IsFresh(cachePath, filePath))
        {
            try
            {
                return await JsonSidecarCache.ReadAsync<List<T>>(cachePath, cancellationToken).ConfigureAwait(false);
            }
            catch (JsonException ex)
            {
                logger.LogWarning(
                    ex,
                    "Cache file {CachePath} could not be read; rebuilding from {SourcePath}.",
                    cachePath,
                    filePath);

                TryDeleteCache(cachePath, logger);
            }
        }

        var items = await loadFromSourceAsync(filePath, cancellationToken).ConfigureAwait(false);

        await JsonSidecarCache.WriteAsync(cachePath, items, cancellationToken).ConfigureAwait(false);

        return items;
    }

    public static async Task SaveAsync<T>(
        string filePath,
        IEnumerable<T> items,
        Func<string, List<T>, CancellationToken, Task> writeToSourceAsync,
        CancellationToken cancellationToken)
    {
        var list = items as List<T> ?? items.ToList();

        await writeToSourceAsync(filePath, list, cancellationToken).ConfigureAwait(false);

        await JsonSidecarCache.WriteAsync($"{filePath}.bin", list, cancellationToken).ConfigureAwait(false);
    }

    private static void TryDeleteCache(string cachePath, ILogger logger)
    {
        try
        {
            File.Delete(cachePath);
        }
        catch (IOException ex)
        {
            logger.LogWarning(ex, "Failed to delete stale cache file {CachePath}.", cachePath);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogWarning(ex, "Failed to delete stale cache file {CachePath}.", cachePath);
        }
    }
}
