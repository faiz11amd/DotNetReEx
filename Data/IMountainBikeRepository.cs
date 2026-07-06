using BikeRental.Data.Models;

namespace BikeRental.Data;

public interface IMountainBikeRepository
{
    IReadOnlyList<MountainBike> GetAll();

    void Save(IEnumerable<MountainBike> bikes);
}