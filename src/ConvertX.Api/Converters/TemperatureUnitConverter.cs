namespace ConvertX.Api.Converters;

/// <summary>
/// Converts between temperature units: Celsius, Fahrenheit, and Kelvin.
/// Temperature cannot use linear factors because its scales have different offsets.
/// All conversions go through Kelvin as the canonical intermediate.
/// </summary>
public sealed class TemperatureUnitConverter : IUnitConverter
{
    public string Category => "Temperature";

    private static readonly HashSet<string> SupportedUnits = new(StringComparer.OrdinalIgnoreCase)
    {
        "celsius", "fahrenheit", "kelvin"
    };

    public bool SupportsUnit(string unit) => SupportedUnits.Contains(unit);

    public double Convert(double value, string fromUnit, string toUnit)
    {
        if (!SupportedUnits.Contains(fromUnit))
            throw new ArgumentException($"Unit '{fromUnit}' is not supported in category 'Temperature'.", nameof(fromUnit));

        if (!SupportedUnits.Contains(toUnit))
            throw new ArgumentException($"Unit '{toUnit}' is not supported in category 'Temperature'.", nameof(toUnit));

        // Step 1: normalise to Kelvin
        var kelvin = fromUnit.ToLowerInvariant() switch
        {
            "celsius"    => value + 273.15,
            "fahrenheit" => (value - 32.0) * 5.0 / 9.0 + 273.15,
            "kelvin"     => value,
            _            => throw new ArgumentException($"Unhandled source unit: {fromUnit}")
        };

        if (kelvin < 0)
            throw new ArgumentOutOfRangeException(nameof(value),
                "The resulting Kelvin temperature is below absolute zero.");

        // Step 2: convert Kelvin to target
        return toUnit.ToLowerInvariant() switch
        {
            "celsius"    => kelvin - 273.15,
            "fahrenheit" => (kelvin - 273.15) * 9.0 / 5.0 + 32.0,
            "kelvin"     => kelvin,
            _            => throw new ArgumentException($"Unhandled target unit: {toUnit}")
        };
    }
}
