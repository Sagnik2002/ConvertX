namespace ConvertX.Api.Converters;

/// <summary>
/// Contract for a unit converter that handles a specific category of units.
/// </summary>
public interface IUnitConverter
{
    /// <summary>
    /// The category name this converter handles (e.g., "Length", "Temperature").
    /// </summary>
    string Category { get; }

    /// <summary>
    /// Determines whether this converter supports the specified unit.
    /// </summary>
    bool SupportsUnit(string unit);

    /// <summary>
    /// Converts a value from <paramref name="fromUnit"/> to <paramref name="toUnit"/>.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when a unit is not supported.</exception>
    double Convert(double value, string fromUnit, string toUnit);
}
