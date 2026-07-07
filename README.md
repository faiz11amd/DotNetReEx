# BikeRental

A .NET 10 minimal API for browsing and renting bikes and accessories, backed by flat sample-data files (XML/JSON) with a JSON sidecar cache.

## Running

```bash
dotnet run
```

The app opens at `/` — a landing page (`wwwroot/index.html`) linking to the Mountain Bikes and Beach Cruisers catalogs and to Swagger UI (`/swagger`). Both catalog pages call the same REST `/api/*` endpoints as Swagger — there is no separate `.ashx`-style API surface anymore.

## Architecture

Single-project, internally layered — no multi-project Clean Architecture split, since the domain (3 entities, flat-file storage) doesn't warrant that overhead. Dependency direction is one way, wired through DI by interface:

```
Endpoints/   →   Services/   →   Data/
(routing)        (business        (repositories + models,
                   logic)          flat-file persistence)
```

- **`Endpoints/`** — one file per feature (`BeachBikeEndpoints`, `MountainBikeEndpoints`, `AccessoryEndpoints`, `ResetEndpoints`), each a `MapXyzEndpoints` extension method on `IEndpointRouteBuilder` that registers Minimal API routes. Depends only on service/repository interfaces.
- **`Services/`** — business rules (renting, resetting, ordering with bundle discounts); one interface + implementation per domain area (`IBeachCruiserService`, `IMountainBikeService`, `IAccessoryService`).
- **`Data/`** — repositories (`IBeachCruiserRepository`, `IMountainBikeRepository`, `IAccessoryRepository`) backed by flat files: XML for beach cruisers, JSON for mountain bikes/accessories. `CachedFileRepository` centralizes a read-through JSON sidecar cache (`.bin` files) shared by all three, with corrupt-cache recovery and logging. `Data/Models/` holds the plain POCOs/records.
- **`Program.cs`** — composition root only: DI registration, middleware pipeline, and calls into `Endpoints/`.
- **`wwwroot/`** — static jQuery front-end (landing page + two catalog pages) that calls the same REST `/api/*` endpoints as Swagger — no separate API surface for the UI.
- **Cross-cutting** — `IOptions<DataFileOptions>` for configurable data-file paths (see Configuration below), global exception handling via `ProblemDetails`, structured `ILogger<T>` logging, Swashbuckle for Swagger.
- **`BikeRental.Tests/`** — xUnit + Moq test suite: `DataTests/`/`ServicesTests/` are isolated unit tests (temp files, mocked repositories); `EndpointTests/` runs the real ASP.NET Core pipeline via `WebApplicationFactory<Program>` against mock data seeded into a per-test temp directory (`MockDataFiles`), so tests never read or mutate the real `SampleData/` files.

There is no external database — the flat files under `SampleData/` are the persistence layer, which is why the whole app runs locally with just `dotnet run`.

## API endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/beach-bikes` | List all beach cruisers |
| GET | `/api/mountain-bikes` | List all mountain bikes |
| GET | `/api/accessories` | List all accessories |
| GET | `/api/accessories/compatible/{bikeType}` | List accessories compatible with `mountain`/`beach` |
| POST | `/api/beach-bikes/{bikeId}/rent` | Rent a beach cruiser |
| POST | `/api/mountain-bikes/{bikeId}/rent` | Rent a mountain bike |
| POST | `/api/accessories/order` | Order accessories; body is `{ "<accessoryId>": <quantity>, ... }` |
| POST | `/api/reset` | Reset all bikes/accessories to their seeded defaults |

Full request/response schemas are in Swagger UI (`/swagger`) in Development.

## Configuration

Data file locations are configured under `DataFiles` in `appsettings.json` (paths are relative to the content root). Defaults point at `SampleData/`, which doubles as this app's local "database" — there is no external database or cloud dependency, so `dotnet run` is sufficient for a full local deployment.

## Tests

```bash
dotnet test
```
