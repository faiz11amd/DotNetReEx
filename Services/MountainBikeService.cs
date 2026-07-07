namespace BikeRental.Services;

public sealed class MountainBikeService(IMountainBikeRepository repo) : IMountainBikeService
{
    private static readonly Dictionary<int, bool> Defaults = new()
    {
        [101] = true,
        [102] = true,
        [103] = false,
        [104] = true,
        [105] = true,
        [106] = false
    };

    public async Task<bool> RentBikeAsync(int bikeId, CancellationToken cancellationToken = default)
    {
        var bikes = await repo.GetAllAsync(cancellationToken).ConfigureAwait(false);

        var bike = bikes.FirstOrDefault(b => b.BikeID == bikeId);

        if (bike is not { IsAvailable: true })
        {
            return false;
        }

        bike.IsAvailable = false;

        await repo.SaveAsync(bikes, cancellationToken).ConfigureAwait(false);

        return true;
    }

    public async Task ResetToDefaultsAsync(CancellationToken cancellationToken = default)
    {
        var bikes = await repo.GetAllAsync(cancellationToken).ConfigureAwait(false);

        foreach (var bike in bikes)
        {
            if (Defaults.TryGetValue(bike.BikeID, out var originalAvailability))
            {
                bike.IsAvailable = originalAvailability;
            }
        }

        await repo.SaveAsync(bikes, cancellationToken).ConfigureAwait(false);
    }
}
