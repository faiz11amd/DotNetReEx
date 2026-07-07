namespace BikeRental.Services;

public sealed class AccessoryService(IAccessoryRepository repo, ILogger<AccessoryService> logger) : IAccessoryService
{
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
    public async Task ResetToDefaultsAsync(CancellationToken cancellationToken = default)
    {
        var accessories = await repo.GetAllAsync(cancellationToken).ConfigureAwait(false);

        foreach (var accessory in accessories)
        {
            if (DefaultStock.TryGetValue(accessory.AccessoryId, out var originalStock))
            {
                accessory.StockCount = originalStock;
            }
        }

        await repo.SaveAsync(accessories, cancellationToken).ConfigureAwait(false);
    }

    // Get all accessories
    public async Task<IReadOnlyList<Accessory>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await repo.GetAllAsync(cancellationToken).ConfigureAwait(false);

    // Get accessories compatible with a bike type
    public async Task<IReadOnlyList<Accessory>> GetCompatibleWithAsync(
        string bikeType,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bikeType);

        var normalizedType = bikeType.ToLowerInvariant();

        var accessories = await repo.GetAllAsync(cancellationToken).ConfigureAwait(false);

        return
        [
            .. accessories.Where(accessory =>
                accessory.CompatibleWith.Contains(normalizedType)
                || accessory.CompatibleWith.Contains("all"))
        ];
    }

    // Process accessory order
    public async Task<AccessoryRequestResult> ProcessOrderAsync(
        IReadOnlyDictionary<int, int> quantities,
        CancellationToken cancellationToken = default)
    {
        if (quantities is null || !quantities.Any(q => q.Value > 0))
        {
            return Fail("No items selected.");
        }

        var inventory = await repo.GetAllAsync(cancellationToken).ConfigureAwait(false);
        var inventoryById = inventory.ToDictionary(a => a.AccessoryId);

        var requestedItems = quantities
            .Where(q => q.Value > 0)
            .ToList();

        // Validate inventory
        foreach (var (accessoryId, quantity) in requestedItems)
        {
            if (!inventoryById.TryGetValue(accessoryId, out var accessory))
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
        var subtotal = requestedItems.Sum(item => inventoryById[item.Key].UnitPrice * item.Value);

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
            inventoryById[accessoryId].StockCount -= quantity;
        }

        await repo.SaveAsync(inventory, cancellationToken).ConfigureAwait(false);

        logger.LogInformation(
            "Processed accessory order for {ItemCount} item(s); bundle discount applied: {BundleApplied}.",
            requestedItems.Count,
            bundleApplied);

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
