using System.Collections.Generic;
using BikeRental.Data;
using BikeRental.Data.Models;

namespace BikeRental.Services;

// Modern .NET 8 version
public class AccessoryService(IAccessoryRepository repo) : IAccessoryService
{
    private readonly IAccessoryRepository _repo = repo;

    // Bundle discount accessory IDs
    private static readonly HashSet<int> BundleIds = [1, 3];

    private const double BundleDiscountRate = 0.10;

    // Default stock configuration
    private static readonly Dictionary<int, int> DefaultStock = new()
    {
        [1] = 15,
        [2] = 8,
        [3] = 20,
        [4] = 6
    };

    // Reset stock counts
    public void ResetToDefaults()
    {
        var accessories = _repo.GetAll();

        foreach (var accessory in accessories)
        {
            if (DefaultStock.TryGetValue(accessory.AccessoryId, out var originalStock))
            {
                accessory.StockCount = originalStock;
            }
        }

        _repo.SaveAsync(accessories).GetAwaiter().GetResult();
    }

    // Get all accessories
    public IReadOnlyList<Accessory> GetAll() => _repo.GetAll();

    // Get accessories compatible with a bike type
    public IReadOnlyList<Accessory> GetCompatibleWith(string bikeType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bikeType);

        var normalizedType = bikeType.ToLowerInvariant();

        return _repo.GetAll()
            .Where(accessory =>
                accessory.CompatibleWith.Contains(normalizedType)
                || accessory.CompatibleWith.Contains("all"))
            .ToList();
    }

    // Process accessory order
    public AccessoryRequestResult ProcessOrder(IReadOnlyDictionary<int, int> quantities)
    {
        if (quantities is null || !quantities.Any(q => q.Value > 0))
        {
            return Fail("No items selected.");
        }

        var inventory = _repo.GetAll();

        var requestedItems = quantities
            .Where(q => q.Value > 0)
            .ToList();

        // Validate inventory
        foreach (var (accessoryId, quantity) in requestedItems)
        {
            var accessory = inventory.FirstOrDefault(a => a.AccessoryId == accessoryId);

            if (accessory is null)
            {
                return Fail($"Accessory #{accessoryId} does not exist.");
            }

            if (accessory.StockCount < quantity)
            {
                return Fail(
                    $"Only {accessory.StockCount} {accessory.Name}(s) in stock.");
            }
        }

        // Calculate subtotal
        var subtotal = requestedItems.Sum(item =>
        {
            var accessory = inventory.First(a => a.AccessoryId == item.Key);

            return accessory.UnitPrice * item.Value;
        });

        // Apply bundle discount
        var requestedIds = requestedItems
            .Select(q => q.Key)
            .ToHashSet();

        var bundleApplied = BundleIds.IsSubsetOf(requestedIds);

        var discount = bundleApplied
            ? Math.Round(subtotal * BundleDiscountRate, 2)
            : 0;

        // Update inventory
        foreach (var (accessoryId, quantity) in requestedItems)
        {
            var accessory = inventory.First(a => a.AccessoryId == accessoryId);

            accessory.StockCount -= quantity;
        }

        _repo.SaveAsync(inventory).GetAwaiter().GetResult();

        return new AccessoryRequestResult
        {
            Success = true,
            Message = bundleApplied
                ? "Bundle discount applied!"
                : "Order confirmed!",

            TotalPrice = Math.Round(subtotal - discount, 2),
            DiscountAmount = discount,
            BundleDiscountApplied = bundleApplied
        };
    }

    // Helper method for failures
    private static AccessoryRequestResult Fail(string message) =>
        new()
        {
            Success = false,
            Message = message,
            TotalPrice = 0,
            DiscountAmount = 0,
            BundleDiscountApplied = false
        };
}