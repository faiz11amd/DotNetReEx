namespace BikeRental.Tests;

/// <summary>
/// Writes small, self-contained mock data files (mirroring the real SampleData schema) into a temp
/// directory so endpoint tests never read from or mutate the application's real SampleData files.
/// </summary>
internal static class MockDataFiles
{
    public const int AvailableMountainBikeId = 101;
    public const int UnavailableMountainBikeId = 103;
    public const int AvailableBeachCruiserId = 1;
    public const int UnavailableBeachCruiserId = 2;
    public const int BundleAccessoryIdOne = 1;
    public const int BundleAccessoryIdTwo = 3;

    private const string BeachCruisersXml =
        """
        <?xml version="1.0" encoding="utf-8"?>
        <beach_cruisers>
          <bike>
            <bike_id>1</bike_id>
            <bike_name>Mock Cruiser</bike_name>
            <color>Blue</color>
            <frame_size>Medium</frame_size>
            <price_per_day>12.50</price_per_day>
            <available>true</available>
            <description>Mock available beach cruiser for tests.</description>
          </bike>
          <bike>
            <bike_id>2</bike_id>
            <bike_name>Mock Cruiser Two</bike_name>
            <color>Red</color>
            <frame_size>Large</frame_size>
            <price_per_day>14.50</price_per_day>
            <available>false</available>
            <description>Mock unavailable beach cruiser for tests.</description>
          </bike>
        </beach_cruisers>
        """;

    private const string MountainBikesJson =
        """
        [
          {"BikeID":101,"ModelName":"Mock Trail Bike","Brand":"MockBrand","GearCount":21,"SuspensionType":"Full","FrameMaterial":"Aluminum","DailyRate":20.0,"IsAvailable":true,"Terrain":"Trail","WeightKg":12.5},
          {"BikeID":103,"ModelName":"Mock Enduro Bike","Brand":"MockBrand","GearCount":24,"SuspensionType":"Full","FrameMaterial":"Carbon","DailyRate":30.0,"IsAvailable":false,"Terrain":"Enduro","WeightKg":14.0}
        ]
        """;

    private const string AccessoriesJson =
        """
        [
          {"AccessoryID":1,"Name":"Mock Bottle","Category":"Hydration","Description":"Mock bottle for tests.","UnitPrice":2.99,"StockCount":10,"CompatibleWith":["mountain","beach"]},
          {"AccessoryID":3,"Name":"Mock Light","Category":"Safety","Description":"Mock light for tests.","UnitPrice":3.49,"StockCount":10,"CompatibleWith":["mountain","beach"]}
        ]
        """;

    public static async Task SeedAsync(string directory)
    {
        await File.WriteAllTextAsync(Path.Combine(directory, "beach_cruisers.xml"), BeachCruisersXml);
        await File.WriteAllTextAsync(Path.Combine(directory, "mountain_bikes.json"), MountainBikesJson);
        await File.WriteAllTextAsync(Path.Combine(directory, "accessories.json"), AccessoriesJson);
    }
}
