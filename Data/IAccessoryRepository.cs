using BikeRental.Data.Models;

namespace BikeRental.Data;

public interface IAccessoryRepository
{
    IReadOnlyList<Accessory> GetAll();

    Task SaveAsync(IEnumerable<Accessory> accessories);
}