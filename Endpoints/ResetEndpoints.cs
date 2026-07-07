namespace BikeRental.Endpoints;

internal static class ResetEndpoints
{
    public static void MapResetEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/reset", async (
            IBeachCruiserService beachService,
            IMountainBikeService mountainService,
            IAccessoryService accessoryService,
            CancellationToken cancellationToken) =>
        {
            await beachService.ResetToDefaultsAsync(cancellationToken);
            await mountainService.ResetToDefaultsAsync(cancellationToken);
            await accessoryService.ResetToDefaultsAsync(cancellationToken);
            return Results.Ok(new { Success = true });
        });
    }
}
