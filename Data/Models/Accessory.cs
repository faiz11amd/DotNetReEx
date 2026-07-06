namespace BikeRental.Data.Models;

// Modern .NET 8 style model
public sealed class Accessory
{
    public int AccessoryId { get; set; }

    public required string Name { get; set; }

    public required string Category { get; set; }

    public required string Description { get; set; }

    public double UnitPrice { get; set; }

    public int StockCount { get; set; }

    public string[] CompatibleWith { get; set; } = [];
}