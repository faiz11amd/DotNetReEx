using BikeRental.Data.Models;
using BikeRental.Data;
using BikeRental.Services;

namespace BikeRental;

/// <summary>
/// Legacy .ashx URL compatibility routes implemented as minimal APIs.
/// </summary>
internal static class LegacyAshxEndpoints
{
    public static void MapLegacyAshxCompatibility(this WebApplication app)
    {
        app.MapMethods("/BikeHandler.ashx", new[] { "GET", "POST" }, (
            HttpRequest request,
            IBeachCruiserRepository beachRepo,
            IMountainBikeRepository mountainRepo,
            IBeachCruiserService beachService,
            IMountainBikeService mountainService) =>
        {
            var action = request.Query["action"].ToString().ToLowerInvariant();
            var bikeType = request.Query["type"].ToString().ToLowerInvariant();

            if (action == "get")
            {
                return bikeType == "mountain"
                    ? Results.Ok(mountainRepo.GetAll())
                    : Results.Ok(beachRepo.GetAll());
            }

            if (action == "rent")
            {
                if (!int.TryParse(request.Query["id"], out var bikeId))
                    return Results.BadRequest(new { Success = false, Message = "Missing or invalid bike id." });

                var success = bikeType == "mountain"
                    ? mountainService.RentBike(bikeId)
                    : beachService.RentBike(bikeId);

                return success
                    ? Results.Ok(new { Success = true })
                    : Results.BadRequest(new { Success = false, Message = "Bike is unavailable or does not exist." });
            }

            if (action == "reset")
            {
                if (bikeType == "mountain")
                    mountainService.ResetToDefaults();
                else if (bikeType == "beach")
                    beachService.ResetToDefaults();
                else
                {
                    beachService.ResetToDefaults();
                    mountainService.ResetToDefaults();
                }

                return Results.Ok(new { Success = true });
            }

            return Results.BadRequest(new { Success = false, Message = "Unsupported action." });
        });

        app.MapMethods("/Handlers/BikeHandler.ashx", new[] { "GET", "POST" }, async (
            HttpRequest request,
            IBeachCruiserRepository beachRepo,
            IMountainBikeRepository mountainRepo,
            IBeachCruiserService beachService,
            IMountainBikeService mountainService,
            CancellationToken cancellationToken) =>
        {
            var action = request.Query["action"].ToString().ToLowerInvariant();

            if (action == "beach" || action == "getbeach")
                return Results.Ok(beachRepo.GetAll());

            if (action == "mountain" || action == "getmountain")
                return Results.Ok(mountainRepo.GetAll());

            if (action == "rent")
            {
                BikeRentPayload? payload;
                try
                {
                    payload = await request.ReadFromJsonAsync<BikeRentPayload>(cancellationToken).ConfigureAwait(false);
                }
                catch
                {
                    return Results.Ok(new { Success = false, Message = "Invalid request payload." });
                }

                if (payload == null || !int.TryParse(payload.BikeId, out var bikeId))
                    return Results.Ok(new { Success = false, Message = "Missing or invalid bike id." });

                var type = (payload.BikeType ?? string.Empty).ToLowerInvariant();
                var success = type == "mountain"
                    ? mountainService.RentBike(bikeId)
                    : beachService.RentBike(bikeId);

                return success
                    ? Results.Ok(new { Success = true, Message = "Bike rented successfully." })
                    : Results.Ok(new { Success = false, Message = "Bike is unavailable or does not exist." });
            }

            if (action == "reset")
            {
                beachService.ResetToDefaults();
                mountainService.ResetToDefaults();
                return Results.Ok(new { Success = true });
            }

            return Results.BadRequest(new { Success = false, Message = "Unsupported action." });
        });

        app.MapPost("/api/bike-handler", (
            BikeHandlerPayload request,
            IBeachCruiserRepository beachRepo,
            IMountainBikeRepository mountainRepo,
            IBeachCruiserService beachService,
            IMountainBikeService mountainService) =>
        {
            var action = (request.Action ?? string.Empty).ToLowerInvariant();

            if (action == "beach" || action == "getbeach")
                return Results.Ok(beachRepo.GetAll());

            if (action == "mountain" || action == "getmountain")
                return Results.Ok(mountainRepo.GetAll());

            if (action == "rent")
            {
                if (!int.TryParse(request.BikeId, out var bikeId))
                    return Results.Ok(new { Success = false, Message = "Missing or invalid bike id." });

                var type = (request.BikeType ?? string.Empty).ToLowerInvariant();
                var success = type == "mountain"
                    ? mountainService.RentBike(bikeId)
                    : beachService.RentBike(bikeId);

                return success
                    ? Results.Ok(new { Success = true, Message = "Bike rented successfully." })
                    : Results.Ok(new { Success = false, Message = "Bike is unavailable or does not exist." });
            }

            if (action == "reset")
            {
                beachService.ResetToDefaults();
                mountainService.ResetToDefaults();
                return Results.Ok(new { Success = true });
            }

            return Results.BadRequest(new { Success = false, Message = "Unsupported action." });
        })
        .WithName("BikeHandlerApi")
        .WithOpenApi();

        app.MapMethods("/AccessoryHandler.ashx", new[] { "GET", "POST" }, async (
            HttpRequest request,
            IAccessoryService accessoryService,
            CancellationToken cancellationToken) =>
        {
            var action = request.Query["action"].ToString().ToLowerInvariant();

            if (action == "get")
                return Results.Ok(accessoryService.GetAll());

            if (action == "compatible")
            {
                var bikeType = request.Query["bikeType"].ToString();
                if (string.IsNullOrWhiteSpace(bikeType))
                    return Results.BadRequest(new { Success = false, Message = "bikeType is required." });

                return Results.Ok(accessoryService.GetCompatibleWith(bikeType));
            }

            if (action == "reset")
            {
                accessoryService.ResetToDefaults();
                return Results.Ok(new { Success = true });
            }

            if (action == "order")
            {
                Dictionary<int, int>? quantities;

                if (request.HasFormContentType)
                {
                    var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
                    quantities = ParseQuantities(form.ToDictionary(k => k.Key, v => v.Value.ToString()));
                }
                else if (request.ContentLength.GetValueOrDefault() > 0)
                {
                    quantities = await request.ReadFromJsonAsync<Dictionary<int, int>>(cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    quantities = ParseQuantities(request.Query.ToDictionary(k => k.Key, v => v.Value.ToString()));
                }

                quantities ??= new Dictionary<int, int>();
                var result = accessoryService.ProcessOrder(quantities);
                return result.Success ? Results.Ok(result) : Results.BadRequest(result);
            }

            return Results.BadRequest(new { Success = false, Message = "Unsupported action." });
        });

        app.MapMethods("/Handlers/AccessoryHandler.ashx", new[] { "GET", "POST" }, async (
            HttpRequest request,
            IAccessoryService accessoryService,
            CancellationToken cancellationToken) =>
        {
            if (HttpMethods.IsGet(request.Method))
            {
                var bikeType = request.Query["bikeType"].ToString();
                if (!string.IsNullOrWhiteSpace(bikeType))
                    return Results.Ok(accessoryService.GetCompatibleWith(bikeType));

                return Results.Ok(accessoryService.GetAll());
            }

            List<AccessoryOrderLine>? orderItems;
            try
            {
                orderItems = await request.ReadFromJsonAsync<List<AccessoryOrderLine>>(cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                return Results.Ok(new AccessoryRequestResult
                {
                    Success = false,
                    Message = "Invalid request payload.",
                    TotalPrice = 0,
                    DiscountAmount = 0,
                    BundleDiscountApplied = false
                });
            }

            var quantities = new Dictionary<int, int>();
            if (orderItems != null)
            {
                foreach (var item in orderItems)
                {
                    if (item.AccessoryID > 0 && item.Quantity > 0)
                        quantities[item.AccessoryID] = item.Quantity;
                }
            }

            var result = accessoryService.ProcessOrder(quantities);
            return Results.Ok(result);
        });
    }

    private static Dictionary<int, int> ParseQuantities(Dictionary<string, string> data)
    {
        var parsed = new Dictionary<int, int>();
        foreach (var pair in data)
        {
            if (int.TryParse(pair.Key, out var id) && int.TryParse(pair.Value, out var qty))
                parsed[id] = qty;
        }

        return parsed;
    }

    private sealed class BikeRentPayload
    {
        public string? BikeType { get; set; }
        public string? BikeId { get; set; }
    }

    private sealed class BikeHandlerPayload
    {
        public string? Action { get; set; }
        public string? BikeType { get; set; }
        public string? BikeId { get; set; }
    }

    private sealed class AccessoryOrderLine
    {
        public int AccessoryID { get; set; }
        public int Quantity { get; set; }
    }
}
