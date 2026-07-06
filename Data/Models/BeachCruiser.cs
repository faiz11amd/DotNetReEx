namespace BikeRental.Data.Models;

// Modern .NET 8 model class
public class BeachCruiser
{
    public int BikeId { get; set; }

    public required string BikeName { get; set; }

    public required string Color { get; set; }

    public required string FrameSize { get; set; }

    public decimal PricePerDay { get; set; }

    public bool Available { get; set; }

    public required string Description { get; set; }
}