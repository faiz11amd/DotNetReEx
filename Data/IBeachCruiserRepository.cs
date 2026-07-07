namespace BikeRental.Data;

/// <summary>Read/write access to the beach cruiser fleet, backed by an XML flat file.</summary>
public interface IBeachCruiserRepository
{
    /// <summary>Returns every beach cruiser in the fleet.</summary>
    Task<IReadOnlyList<BeachCruiser>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Overwrites the fleet with the given bikes and refreshes the read cache.</summary>
    Task SaveAsync(IEnumerable<BeachCruiser> bikes, CancellationToken cancellationToken = default);
}
