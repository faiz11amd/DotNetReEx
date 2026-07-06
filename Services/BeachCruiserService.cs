using BikeRental.Data;

namespace BikeRental.Services;

// Beach cruiser business logic service
public class BeachCruiserService(IBeachCruiserRepository repo) : IBeachCruiserService
{
    private readonly IBeachCruiserRepository _repo = repo;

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
    public bool RentBike(int bikeId)
    {
        var bikes = _repo.GetAll();

        var bike = bikes.FirstOrDefault(b => b.BikeId == bikeId);

        if (bike is null || !bike.Available)
        {
            return false;
        }

        bike.Available = false;

        _repo.Save(bikes);

        return true;
    }

    // Reset bikes to default availability
    public void ResetToDefaults()
    {
        var bikes = _repo.GetAll();

        foreach (var bike in bikes)
        {
            if (Defaults.TryGetValue(bike.BikeId, out var original))
            {
                bike.Available = original;
            }
        }

        _repo.Save(bikes);
    }
}