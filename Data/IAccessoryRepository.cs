namespace BikeRental.Data;

/// <summary>Read/write access to the accessory catalog, backed by a JSON flat file.</summary>
public interface IAccessoryRepository
{
    /// <summary>Returns every accessory in the catalog.</summary>
    Task<IReadOnlyList<Accessory>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Overwrites the catalog with the given accessories and refreshes the read cache.</summary>
    Task SaveAsync(IEnumerable<Accessory> accessories, CancellationToken cancellationToken = default);
}
