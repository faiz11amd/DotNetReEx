namespace BikeRental.Endpoints;

internal static class AccessoryEndpoints
{
    public static void MapAccessoryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/accessories", async (IAccessoryService accessoryService, CancellationToken cancellationToken) =>
            Results.Ok(await accessoryService.GetAllAsync(cancellationToken)));

        app.MapGet("/api/accessories/compatible/{bikeType}", async (
            string bikeType,
            IAccessoryService accessoryService,
            CancellationToken cancellationToken) =>
            Results.Ok(await accessoryService.GetCompatibleWithAsync(bikeType, cancellationToken)));

        app.MapPost("/api/accessories/order", async (
            Dictionary<int, int> quantities,
            IAccessoryService accessoryService,
            CancellationToken cancellationToken) =>
        {
            AccessoryRequestResult result = await accessoryService.ProcessOrderAsync(quantities, cancellationToken);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}
