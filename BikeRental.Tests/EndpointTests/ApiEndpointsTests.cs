namespace BikeRental.Tests;

/// <summary>
/// End-to-end coverage for the modern REST <c>/api/*</c> endpoints, run against the real ASP.NET Core
/// pipeline with mock data seeded into an isolated temp directory per test.
/// </summary>
public sealed class ApiEndpointsTests : IAsyncLifetime
{
    private readonly string _dataDirectory = Directory.CreateTempSubdirectory("BikeRentalTests").FullName;
    private BikeRentalWebApplicationFactory _factory = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        await MockDataFiles.SeedAsync(_dataDirectory);
        _factory = new BikeRentalWebApplicationFactory(_dataDirectory);
        _client = _factory.CreateClient();
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _factory.Dispose();
        Directory.Delete(_dataDirectory, recursive: true);
        return Task.CompletedTask;
    }

    private sealed record SuccessResponse(bool Success, string? Message);

    [Fact]
    public async Task GetBeachBikes_ReturnsSeededBikes()
    {
        var bikes = await _client.GetFromJsonAsync<List<BeachCruiser>>("/api/beach-bikes");

        Assert.NotEmpty(bikes!);
    }

    [Fact]
    public async Task GetMountainBikes_ReturnsSeededBikes()
    {
        var bikes = await _client.GetFromJsonAsync<List<MountainBike>>("/api/mountain-bikes");

        Assert.NotEmpty(bikes!);
    }

    [Fact]
    public async Task GetAccessories_ReturnsSeededAccessories()
    {
        var accessories = await _client.GetFromJsonAsync<List<Accessory>>("/api/accessories");

        Assert.NotEmpty(accessories!);
    }

    [Fact]
    public async Task GetCompatibleAccessories_ReturnsAccessoriesForBikeType()
    {
        var accessories = await _client.GetFromJsonAsync<List<Accessory>>("/api/accessories/compatible/mountain");

        Assert.NotEmpty(accessories!);
    }

    [Fact]
    public async Task RentBeachBike_ReturnsOk_WhenBikeAvailable()
    {
        var response = await _client.PostAsync(
            $"/api/beach-bikes/{MockDataFiles.AvailableBeachCruiserId}/rent", content: null);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SuccessResponse>();
        Assert.True(result!.Success);
    }

    [Fact]
    public async Task RentBeachBike_ReturnsBadRequest_WhenBikeUnavailable()
    {
        var response = await _client.PostAsync(
            $"/api/beach-bikes/{MockDataFiles.UnavailableBeachCruiserId}/rent", content: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SuccessResponse>();
        Assert.False(result!.Success);
    }

    [Fact]
    public async Task RentMountainBike_ReturnsOk_WhenBikeAvailable()
    {
        var response = await _client.PostAsync(
            $"/api/mountain-bikes/{MockDataFiles.AvailableMountainBikeId}/rent", content: null);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SuccessResponse>();
        Assert.True(result!.Success);
    }

    [Fact]
    public async Task RentMountainBike_ReturnsBadRequest_WhenBikeUnavailable()
    {
        var response = await _client.PostAsync(
            $"/api/mountain-bikes/{MockDataFiles.UnavailableMountainBikeId}/rent", content: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RentMountainBike_ReturnsBadRequest_WhenBikeDoesNotExist()
    {
        var response = await _client.PostAsync("/api/mountain-bikes/9999/rent", content: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task OrderAccessories_AppliesBundleDiscount_ForSeededBundleIds()
    {
        var quantities = new Dictionary<int, int>
        {
            [MockDataFiles.BundleAccessoryIdOne] = 1,
            [MockDataFiles.BundleAccessoryIdTwo] = 1
        };

        var response = await _client.PostAsJsonAsync("/api/accessories/order", quantities);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<AccessoryRequestResult>();
        Assert.True(result!.Success);
        Assert.True(result.BundleDiscountApplied);
    }

    [Fact]
    public async Task OrderAccessories_ReturnsBadRequest_WhenAccessoryDoesNotExist()
    {
        var quantities = new Dictionary<int, int> { [9999] = 1 };

        var response = await _client.PostAsJsonAsync("/api/accessories/order", quantities);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<AccessoryRequestResult>();
        Assert.False(result!.Success);
    }

    [Fact]
    public async Task Reset_RestoresRentedBikeAvailability()
    {
        await _client.PostAsync($"/api/mountain-bikes/{MockDataFiles.AvailableMountainBikeId}/rent", content: null);

        var resetResponse = await _client.PostAsync("/api/reset", content: null);
        resetResponse.EnsureSuccessStatusCode();

        var bikes = await _client.GetFromJsonAsync<List<MountainBike>>("/api/mountain-bikes");
        Assert.True(bikes!.Single(b => b.BikeID == MockDataFiles.AvailableMountainBikeId).IsAvailable);
    }
}
