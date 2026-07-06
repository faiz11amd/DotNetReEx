using BikeRental.Data.Models;

namespace BikeRental.Services;

// Modern .NET 8 style interface
public interface IAccessoryService
{
    IReadOnlyList<Accessory> GetAll();

    IReadOnlyList<Accessory> GetCompatibleWith(string bikeType);

    AccessoryRequestResult ProcessOrder(
        IReadOnlyDictionary<int, int> quantities);

    void ResetToDefaults();
}