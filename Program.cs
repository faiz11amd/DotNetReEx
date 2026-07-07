using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
});
builder.Services.AddProblemDetails();

builder.Services
    .AddOptions<DataFileOptions>()
    .Bind(builder.Configuration.GetSection(DataFileOptions.SectionName))
    .ValidateOnStart();

builder.Services.AddScoped<IBeachCruiserRepository>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var dataFiles = sp.GetRequiredService<IOptions<DataFileOptions>>().Value;
    var path = Path.Combine(env.ContentRootPath, dataFiles.BeachCruisers);
    return new BeachCruiserRepository(path, sp.GetRequiredService<ILogger<BeachCruiserRepository>>());
});
builder.Services.AddScoped<IMountainBikeRepository>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var dataFiles = sp.GetRequiredService<IOptions<DataFileOptions>>().Value;
    var path = Path.Combine(env.ContentRootPath, dataFiles.MountainBikes);
    return new MountainBikeRepository(path, sp.GetRequiredService<ILogger<MountainBikeRepository>>());
});
builder.Services.AddScoped<IAccessoryRepository>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var dataFiles = sp.GetRequiredService<IOptions<DataFileOptions>>().Value;
    var path = Path.Combine(env.ContentRootPath, dataFiles.Accessories);
    return new AccessoryRepository(path, sp.GetRequiredService<ILogger<AccessoryRepository>>());
});

builder.Services.AddScoped<IBeachCruiserService, BeachCruiserService>();
builder.Services.AddScoped<IMountainBikeService, MountainBikeService>();
builder.Services.AddScoped<IAccessoryService, AccessoryService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();

// Disable static-file caching in Development so edits to wwwroot/*.html are visible on the next
// request instead of being masked by the browser's cache of a stale ETag/Last-Modified response.
app.UseStaticFiles(app.Environment.IsDevelopment()
    ? new StaticFileOptions
    {
        OnPrepareResponse = context =>
        {
            context.Context.Response.Headers.CacheControl = "no-cache, no-store";
            context.Context.Response.Headers.Pragma = "no-cache";
            context.Context.Response.Headers.Expires = "-1";
        }
    }
    : new StaticFileOptions());

app.MapBeachBikeEndpoints();
app.MapMountainBikeEndpoints();
app.MapAccessoryEndpoints();
app.MapResetEndpoint();

app.Run();
