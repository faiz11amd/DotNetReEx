using System.Text.Json;

namespace BikeRental.Data;

public sealed class AccessoryRepository(string filePath, ILogger<AccessoryRepository> logger) : IAccessoryRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public Task<IReadOnlyList<Accessory>> GetAllAsync(CancellationToken cancellationToken = default) =>
        CachedFileRepository.GetAllAsync(filePath, IsolatedDataLoader.LoadAccessoriesAsync, logger, cancellationToken);

    public Task SaveAsync(IEnumerable<Accessory> accessories, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(accessories);

        return CachedFileRepository.SaveAsync(filePath, accessories, WriteAsync, cancellationToken);
    }

    private static async Task WriteAsync(string path, List<Accessory> accessories, CancellationToken cancellationToken)
    {
        await using var stream = File.Create(path);

        await JsonSerializer.SerializeAsync(stream, accessories, JsonOptions, cancellationToken).ConfigureAwait(false);
    }
}
