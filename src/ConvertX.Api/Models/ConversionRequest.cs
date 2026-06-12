namespace ConvertX.Api.Models;

/// <summary>
/// Represents a unit conversion request.
/// </summary>
public sealed record ConversionRequest
{
    /// <summary>
    /// The numerical value to convert.
    /// </summary>
    public double Value { get; init; }

    /// <summary>
    /// The source unit identifier (e.g., "celsius", "meter").
    /// </summary>
    public string FromUnit { get; init; } = string.Empty;

    /// <summary>
    /// The target unit identifier (e.g., "fahrenheit", "foot").
    /// </summary>
    public string ToUnit { get; init; } = string.Empty;
}
