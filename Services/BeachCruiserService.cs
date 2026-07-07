namespace BikeRental.Services;

// Beach cruiser business logic service
public sealed class BeachCruiserService(IBeachCruiserRepository repo) : IBeachCruiserService
{
    // Default bike availability states
    private static readonly Dictionary<int, bool> Defaults = new()
    {
        [1] = true,
        [2] = true,
        [3] = false,
        [4] = true,
        [5] = true,
        [6] = false
    };

    // Rent a bike
    public async Task<bool> RentBikeAsync(int bikeId, CancellationToken cancellationToken = default)
    {
        var bikes = await repo.GetAllAsync(cancellationToken).ConfigureAwait(false);

        var bike = bikes.FirstOrDefault(b => b.BikeId == bikeId);

        if (bike is null || !bike.Available)
        {
            return false;
        }

        bike.Available = false;

        await repo.SaveAsync(bikes, cancellationToken).ConfigureAwait(false);

        return true;
    }

    // Reset bikes to default availability
    public async Task ResetToDefaultsAsync(CancellationToken cancellationToken = default)
    {
        var bikes = await repo.GetAllAsync(cancellationToken).ConfigureAwait(false);

        foreach (var bike in bikes)
        {
            if (Defaults.TryGetValue(bike.BikeId, out var original))
            {
                bike.Available = original;
            }
        }

        await repo.SaveAsync(bikes, cancellationToken).ConfigureAwait(false);
    }
}
