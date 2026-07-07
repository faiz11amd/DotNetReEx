using System.Text.Json;

namespace BikeRental.Data;

public sealed class MountainBikeRepository(string filePath, ILogger<MountainBikeRepository> logger)
    : IMountainBikeRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public Task<IReadOnlyList<MountainBike>> GetAllAsync(CancellationToken cancellationToken = default) =>
        CachedFileRepository.GetAllAsync(filePath, IsolatedDataLoader.LoadMountainBikesAsync, logger, cancellationToken);

    public Task SaveAsync(IEnumerable<MountainBike> bikes, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bikes);

        return CachedFileRepository.SaveAsync(filePath, bikes, WriteAsync, cancellationToken);
    }

    private static async Task WriteAsync(string path, List<MountainBike> bikes, CancellationToken cancellationToken)
    {
        await using var stream = File.Create(path);

        await JsonSerializer.SerializeAsync(stream, bikes, JsonOptions, cancellationToken).ConfigureAwait(false);
    }
}
