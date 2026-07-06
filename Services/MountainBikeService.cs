using BikeRental.Data;

namespace BikeRental.Services;

public sealed class MountainBikeService(IMountainBikeRepository repo)
    : IMountainBikeService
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

    // Primary constructor injection (.NET 8 / C# 12)
    private readonly IMountainBikeRepository _repo = repo;

    public bool RentBike(int bikeId)
    {
        var bikes = _repo.GetAll();

        var bike = bikes.FirstOrDefault(b => b.BikeID == bikeId);

        if (bike is not { IsAvailable: true })
        {
            return false;
        }

        bike.IsAvailable = false;

        _repo.Save(bikes);

        return true;
    }

    public void ResetToDefaults()
    {
        var bikes = _repo.GetAll();

        foreach (var bike in bikes)
        {
            if (Defaults.TryGetValue(bike.BikeID, out var originalAvailability))
            {
                bike.IsAvailable = originalAvailability;
            }
        }

        _repo.Save(bikes);
    }
}