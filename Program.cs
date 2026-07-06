using BikeRental;
using BikeRental.Data.Models;
using BikeRental.Data;
using BikeRental.Services;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
});

// Major DI change:
// Register repositories/services by interface to remove concrete coupling from API handlers.
builder.Services.AddScoped<IBeachCruiserRepository>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var path = Path.Combine(env.ContentRootPath, "SampleData", "beach_cruisers.xml");
    return new BeachCruiserRepository(path);
});
builder.Services.AddScoped<IMountainBikeRepository>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var path = Path.Combine(env.ContentRootPath, "SampleData", "mountain_bikes.json");
    return new MountainBikeRepository(path);
});
builder.Services.AddScoped<IAccessoryRepository>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var path = Path.Combine(env.ContentRootPath, "SampleData", "accessories.json");
    return new AccessoryRepository(path);
});

builder.Services.AddScoped<IBeachCruiserService, BeachCruiserService>();
builder.Services.AddScoped<IMountainBikeService, MountainBikeService>();
builder.Services.AddScoped<IAccessoryService, AccessoryService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(app.Environment.ContentRootPath)
});

app.MapGet("/api/beach-bikes", (IBeachCruiserRepository beachRepo) =>
    Results.Ok(beachRepo.GetAll()));

app.MapGet("/api/mountain-bikes", (IMountainBikeRepository mountainRepo) =>
    Results.Ok(mountainRepo.GetAll()));

app.MapGet("/api/accessories", (IAccessoryService accessoryService) =>
    Results.Ok(accessoryService.GetAll()));

app.MapGet("/api/accessories/compatible/{bikeType}", (string bikeType, IAccessoryService accessoryService) =>
    Results.Ok(accessoryService.GetCompatibleWith(bikeType)));

app.MapPost("/api/beach-bikes/{bikeId:int}/rent", (int bikeId, IBeachCruiserService beachService) =>
{
    var success = beachService.RentBike(bikeId);
    return success
        ? Results.Ok(new { Success = true })
        : Results.BadRequest(new { Success = false, Message = "Bike is unavailable or does not exist." });
});

app.MapPost("/api/mountain-bikes/{bikeId:int}/rent", (int bikeId, IMountainBikeService mountainService) =>
{
    var success = mountainService.RentBike(bikeId);
    return success
        ? Results.Ok(new { Success = true })
        : Results.BadRequest(new { Success = false, Message = "Bike is unavailable or does not exist." });
});

app.MapPost("/api/accessories/order", (Dictionary<int, int> quantities, IAccessoryService accessoryService) =>
{
    AccessoryRequestResult result = accessoryService.ProcessOrder(quantities);
    return result.Success ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapPost("/api/reset", (
    IBeachCruiserService beachService,
    IMountainBikeService mountainService,
    IAccessoryService accessoryService) =>
{
    beachService.ResetToDefaults();
    mountainService.ResetToDefaults();
    accessoryService.ResetToDefaults();
    return Results.Ok(new { Success = true });
});

app.MapLegacyAshxCompatibility();

app.Run();
