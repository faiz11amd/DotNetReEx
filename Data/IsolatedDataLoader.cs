using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using BikeRental.Data.Models;

namespace BikeRental.Data;

/// <summary>
/// Loads sample data files in-process for .NET 8.
/// </summary>
internal static class IsolatedDataLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static List<BeachCruiser> LoadBeachCruisers(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var root = XDocument.Load(filePath).Root
                   ?? throw new InvalidDataException("Missing root element.");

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

    public static List<MountainBike> LoadMountainBikes(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<List<MountainBike>>(json, JsonOptions) ?? [];
    }

    public static List<Accessory> LoadAccessories(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<List<Accessory>>(json, JsonOptions) ?? [];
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