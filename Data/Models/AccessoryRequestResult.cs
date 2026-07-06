namespace BikeRental.Data.Models;

// Modern .NET 8 style DTO/Response model
public sealed record class AccessoryRequestResult
{
    public required bool Success { get; init; }

    public required string Message { get; init; }

    public required double TotalPrice { get; init; }

    public required double DiscountAmount { get; init; }

    public required bool BundleDiscountApplied { get; init; }
}