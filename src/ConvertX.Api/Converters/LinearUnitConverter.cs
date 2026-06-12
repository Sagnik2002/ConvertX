namespace ConvertX.Api.Converters;

/// <summary>
/// Converts units that have a linear relationship to a common base unit.
/// All conversion factors represent: "how many base units equal one of this unit".
/// </summary>
/// <remarks>
/// Example for Length (base = meter):
///   1 kilometer = 1000 meters → factor = 1000
///   1 inch      = 0.0254 m   → factor = 0.0254
///
/// Algorithm: value × fromFactor → base, then base / toFactor → result.
/// </remarks>
public sealed class LinearUnitConverter : IUnitConverter
{
    private readonly Dictionary<string, double> _factors;

    public string Category { get; }

    /// <param name="category">Human-readable category name.</param>
    /// <param name="factors">Map of unit id → factor relative to base unit.</param>
    public LinearUnitConverter(string category, IReadOnlyDictionary<string, double> factors)
    {
        Category = category;
        _factors = new Dictionary<string, double>(factors, StringComparer.OrdinalIgnoreCase);
    }

    public bool SupportsUnit(string unit) =>
        _factors.ContainsKey(unit);

    public double Convert(double value, string fromUnit, string toUnit)
    {
        if (!_factors.TryGetValue(fromUnit, out var fromFactor))
            throw new ArgumentException($"Unit '{fromUnit}' is not supported in category '{Category}'.", nameof(fromUnit));

        if (!_factors.TryGetValue(toUnit, out var toFactor))
            throw new ArgumentException($"Unit '{toUnit}' is not supported in category '{Category}'.", nameof(toUnit));

        // Convert to base unit, then to target unit
        var baseValue = value * fromFactor;
        return baseValue / toFactor;
    }
}
