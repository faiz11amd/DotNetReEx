namespace BikeRental.Endpoints;

/// <summary>Response shaping shared across endpoint groups.</summary>
internal static class EndpointResults
{
    /// <summary>Shared success/failure shaping for the "rent a bike" endpoints.</summary>
    public static IResult RentResult(bool success) =>
        success
            ? Results.Ok(new { Success = true })
            : Results.BadRequest(new { Success = false, Message = "Bike is unavailable or does not exist." });
}
