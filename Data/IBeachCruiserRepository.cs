using BikeRental.Data.Models;

namespace BikeRental.Data;

// Modern .NET 8 interface
public interface IBeachCruiserRepository
{
    IReadOnlyList<BeachCruiser> GetAll();

    void Save(IEnumerable<BeachCruiser> bikes);
}