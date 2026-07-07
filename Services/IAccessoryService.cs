namespace BikeRental.Services;

/// <summary>Business logic for browsing, ordering, and resetting accessory inventory.</summary>
public interface IAccessoryService
{
    /// <summary>Returns every accessory, regardless of bike-type compatibility.</summary>
    Task<IReadOnlyList<Accessory>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns accessories compatible with the given bike type (or marked compatible with "all").</summary>
    Task<IReadOnlyList<Accessory>> GetCompatibleWithAsync(string bikeType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates stock for the requested accessory IDs and quantities, applies the bundle discount when
    /// applicable, and persists the updated stock counts. Returns a failure result instead of throwing
    /// when the order can't be fulfilled.
    /// </summary>
    Task<AccessoryRequestResult> ProcessOrderAsync(
        IReadOnlyDictionary<int, int> quantities,
        CancellationToken cancellationToken = default);

    /// <summary>Restores every accessory's stock count to its seeded default.</summary>
    Task ResetToDefaultsAsync(CancellationToken cancellationToken = default);
}
