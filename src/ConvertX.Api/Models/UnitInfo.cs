namespace ConvertX.Api.Models;

/// <summary>
/// Describes a single supported unit of measurement.
/// </summary>
public sealed record UnitInfo
{
    /// <summary>Unique identifier used in API calls (e.g., "celsius").</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Human-readable display name (e.g., "Celsius").</summary>
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>Optional symbol or abbreviation (e.g., "°C").</summary>
    public string? Symbol { get; init; }

    /// <summary>The category this unit belongs to (e.g., "Temperature").</summary>
    public string Category { get; init; } = string.Empty;
}
