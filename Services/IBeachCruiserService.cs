namespace BikeRental.Services;

/// <summary>Business logic for renting and resetting beach cruisers.</summary>
public interface IBeachCruiserService
{
    /// <summary>Marks the bike unavailable and returns <see langword="true"/>; returns <see langword="false"/> if it doesn't exist or is already rented.</summary>
    Task<bool> RentBikeAsync(int bikeId, CancellationToken cancellationToken = default);

    /// <summary>Restores every beach cruiser's availability to its seeded default.</summary>
    Task ResetToDefaultsAsync(CancellationToken cancellationToken = default);
}
