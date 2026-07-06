namespace BikeRental.Services;

// Modern .NET 8 interface
public interface IBeachCruiserService
{
    bool RentBike(int bikeId);

    void ResetToDefaults();
}
