using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;

namespace BikeRental.Data;

/// <summary>
/// Loads sample data files in-process for .NET 10.
/// </summary>
internal static class IsolatedDataLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static async Task<List<BeachCruiser>> LoadBeachCruisersAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        await using var stream = File.OpenRead(filePath);

        var document = await XDocument.LoadAsync(stream, LoadOptions.None, cancellationToken).ConfigureAwait(false);

        var root = document.Root ?? throw new InvalidDataException("Missing root element.");

        return
        [
            .. root.Elements("bike").Select(el => new BeachCruiser
            {
                BikeId = ParseRequiredInt(el, "bike_id"),
                BikeName = GetRequiredValue(el, "bike_name"),
                Color = GetRequiredValue(el, "color"),
                FrameSize = GetRequiredValue(el, "frame_size"),
                PricePerDay = ParseRequiredDecimal(el, "price_per_day"),
                Available = ParseRequiredBool(el, "available"),
                Description = GetRequiredValue(el, "description")
            })
        ];
    }

    public static async Task<List<MountainBike>> LoadMountainBikesAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        await using var stream = File.OpenRead(filePath);

        return await JsonSerializer.DeserializeAsync<List<MountainBike>>(stream, JsonOptions, cancellationToken)
                   .ConfigureAwait(false)
               ?? [];
    }

    public static async Task<List<Accessory>> LoadAccessoriesAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        await using var stream = File.OpenRead(filePath);

        return await JsonSerializer.DeserializeAsync<List<Accessory>>(stream, JsonOptions, cancellationToken)
                   .ConfigureAwait(false)
               ?? [];
    }

    private static string GetRequiredValue(XElement parent, string elementName) =>
        parent.Element(elementName)?.Value
        ?? throw new InvalidDataException($"Missing element '{elementName}'.");

    private static int ParseRequiredInt(XElement parent, string elementName) =>
        int.Parse(GetRequiredValue(parent, elementName), CultureInfo.InvariantCulture);

    private static decimal ParseRequiredDecimal(XElement parent, string elementName) =>
        decimal.Parse(GetRequiredValue(parent, elementName), CultureInfo.InvariantCulture);

    private static bool ParseRequiredBool(XElement parent, string elementName) =>
        bool.Parse(GetRequiredValue(parent, elementName));
}
