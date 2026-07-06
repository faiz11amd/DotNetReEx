using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using BikeRental.Data.Models;

namespace BikeRental.Data;

// Modern .NET 8 implementation
public class BeachCruiserRepository : IBeachCruiserRepository
{
    private readonly string _filePath;

    public BeachCruiserRepository(string filePath)
    {
        _filePath = filePath;
    }

    // Reads from JSON cache if fresh; otherwise loads from XML
    public IReadOnlyList<BeachCruiser> GetAll()
    {
        var cachePath = $"{_filePath}.bin";

        if (JsonSidecarCache.IsFresh(cachePath, _filePath))
        {
            try
            {
                return JsonSidecarCache.Read<List<BeachCruiser>>(cachePath)
                       ?? [];
            }
            catch (JsonException)
            {
                // Stale cache (e.g. schema or JSON property naming changed); drop and rebuild from XML.
                try
                {
                    File.Delete(cachePath);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }
        }

        var bikes = IsolatedDataLoader.LoadBeachCruisers(_filePath);

        JsonSidecarCache.Write(cachePath, bikes);

        return bikes;
    }

    public void Save(IEnumerable<BeachCruiser> bikes)
    {
        var list = bikes is List<BeachCruiser> typed ? typed : bikes.ToList();

        var document = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("beach_cruisers",
                list.Select(bike => new XElement("bike",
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

        document.Save(_filePath);

        // Refresh cache after save
        JsonSidecarCache.Write($"{_filePath}.bin", list);
    }
}