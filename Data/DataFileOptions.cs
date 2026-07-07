namespace BikeRental.Data;

/// <summary>
/// Content-root-relative paths to the flat-file data sources, bound from the "DataFiles" configuration section.
/// </summary>
public sealed class DataFileOptions
{
    public const string SectionName = "DataFiles";

    public required string BeachCruisers { get; init; }

    public required string MountainBikes { get; init; }

    public required string Accessories { get; init; }
}
