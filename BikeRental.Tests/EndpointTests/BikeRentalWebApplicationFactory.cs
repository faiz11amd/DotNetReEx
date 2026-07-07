namespace BikeRental.Tests;

/// <summary>
/// Boots the real app pipeline via <see cref="WebApplicationFactory{TEntryPoint}"/> but points its
/// data files at a seeded temp directory, so endpoint tests exercise the actual routes/DI/middleware
/// without reading from or mutating the application's real SampleData files.
/// </summary>
internal sealed class BikeRentalWebApplicationFactory(string dataDirectory) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DataFiles:BeachCruisers"] = Path.Combine(dataDirectory, "beach_cruisers.xml"),
                ["DataFiles:MountainBikes"] = Path.Combine(dataDirectory, "mountain_bikes.json"),
                ["DataFiles:Accessories"] = Path.Combine(dataDirectory, "accessories.json")
            });
        });
    }
}
