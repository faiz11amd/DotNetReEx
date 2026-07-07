namespace BikeRental.Endpoints;

internal static class MountainBikeEndpoints
{
    public static void MapMountainBikeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/mountain-bikes", async (IMountainBikeRepository mountainRepo, CancellationToken cancellationToken) =>
            Results.Ok(await mountainRepo.GetAllAsync(cancellationToken)));

        app.MapPost("/api/mountain-bikes/{bikeId:int}/rent", async (
            int bikeId,
            IMountainBikeService mountainService,
            CancellationToken cancellationToken) =>
            EndpointResults.RentResult(await mountainService.RentBikeAsync(bikeId, cancellationToken)));
    }
}
