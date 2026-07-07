using System.Globalization;
using System.Xml.Linq;

namespace BikeRental.Data;

public sealed class BeachCruiserRepository(string filePath, ILogger<BeachCruiserRepository> logger)
    : IBeachCruiserRepository
{
    public Task<IReadOnlyList<BeachCruiser>> GetAllAsync(CancellationToken cancellationToken = default) =>
        CachedFileRepository.GetAllAsync(filePath, IsolatedDataLoader.LoadBeachCruisersAsync, logger, cancellationToken);

    public Task SaveAsync(IEnumerable<BeachCruiser> bikes, CancellationToken cancellationToken = default) =>
        CachedFileRepository.SaveAsync(filePath, bikes, WriteAsync, cancellationToken);

    private static async Task WriteAsync(string path, List<BeachCruiser> bikes, CancellationToken cancellationToken)
    {
        var document = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("beach_cruisers",
                bikes.Select(bike => new XElement("bike",
                    new XElement("bike_id", bike.BikeId),
                    new XElement("bike_name", bike.BikeName),
                    new XElement("color", bike.Color),
                    new XElement("frame_size", bike.FrameSize),
                    new XElement(
                        "price_per_day",
                        bike.PricePerDay.ToString(CultureInfo.InvariantCulture)
                    ),
                    new XElement(
                        "available",
                        bike.Available.ToString().ToLowerInvariant()
                    ),
                    new XElement("description", bike.Description)
                ))
            )
        );

        await using var stream = File.Create(path);

        await document.SaveAsync(stream, SaveOptions.None, cancellationToken).ConfigureAwait(false);
    }
}
