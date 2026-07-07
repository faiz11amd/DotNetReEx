namespace BikeRental.Data;

/// <summary>Read/write access to the mountain bike fleet, backed by a JSON flat file.</summary>
public interface IMountainBikeRepository
{
    /// <summary>Returns every mountain bike in the fleet.</summary>
    Task<IReadOnlyList<MountainBike>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Overwrites the fleet with the given bikes and refreshes the read cache.</summary>
    Task SaveAsync(IEnumerable<MountainBike> bikes, CancellationToken cancellationToken = default);
}
