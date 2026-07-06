namespace BikeRental.Data.Models;

// Full modern .NET 8 style model
public sealed class MountainBike
{
    public required int BikeID { get; init; }

    public required string ModelName { get; init; }

    public required string Brand { get; init; }

    public required int GearCount { get; init; }

    public required string SuspensionType { get; init; }

    public required string FrameMaterial { get; init; }

    public required double DailyRate { get; init; }

    public required bool IsAvailable { get; set; }

    public required string Terrain { get; init; }

    public required double WeightKg { get; init; }
}