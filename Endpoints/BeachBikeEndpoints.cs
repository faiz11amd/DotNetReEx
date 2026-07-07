namespace BikeRental.Endpoints;

internal static class BeachBikeEndpoints
{
    public static void MapBeachBikeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/beach-bikes", async (IBeachCruiserRepository beachRepo, CancellationToken cancellationToken) =>
            Results.Ok(await beachRepo.GetAllAsync(cancellationToken)));

        app.MapPost("/api/beach-bikes/{bikeId:int}/rent", async (
            int bikeId,
            IBeachCruiserService beachService,
            CancellationToken cancellationToken) =>
            EndpointResults.RentResult(await beachService.RentBikeAsync(bikeId, cancellationToken)));
    }
}
