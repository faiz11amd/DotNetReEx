namespace BikeRental.Services;

// .NET 8 style interface
public interface IMountainBikeService
{
    bool RentBike(int bikeId);

    void ResetToDefaults();
}