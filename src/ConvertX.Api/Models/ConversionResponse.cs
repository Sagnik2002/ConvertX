namespace ConvertX.Api.Models;

/// <summary>
/// Represents the result of a unit conversion operation.
/// </summary>
public sealed record ConversionResponse
{
    /// <summary>The original value provided by the caller.</summary>
    public double InputValue { get; init; }

    /// <summary>The source unit used in the conversion.</summary>
    public string FromUnit { get; init; } = string.Empty;

    /// <summary>The converted result value.</summary>
    public double OutputValue { get; init; }

    /// <summary>The target unit of the conversion.</summary>
    public string ToUnit { get; init; } = string.Empty;

    /// <summary>The category this conversion belongs to (e.g., "Length").</summary>
    public string Category { get; init; } = string.Empty;
}
