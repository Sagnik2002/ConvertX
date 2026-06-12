using ConvertX.Api.Models;

namespace ConvertX.Api.Data;

/// <summary>
/// Static definition of all supported units and their metadata.
/// Centralised here so unit definitions are a single source of truth.
/// </summary>
/// <remarks>
/// Future: Replace with a database-backed repository when hundreds of units
/// need to be managed dynamically.  The IUnitRegistry interface will remain
/// stable — only the data source changes.
/// </remarks>
public static class UnitDefinitions
{
    // ──────────────────────────────────────────────────────────────────────
    // Length  (base unit: meter)
    // ──────────────────────────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<string, double> LengthFactors =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["meter"]       = 1.0,
            ["kilometer"]   = 1_000.0,
            ["centimeter"]  = 0.01,
            ["millimeter"]  = 0.001,
            ["micrometer"]  = 1e-6,
            ["nanometer"]   = 1e-9,
            ["mile"]        = 1_609.344,
            ["yard"]        = 0.9144,
            ["foot"]        = 0.3048,
            ["inch"]        = 0.0254,
            ["nautical_mile"] = 1_852.0,
        };

    // ──────────────────────────────────────────────────────────────────────
    // Weight / Mass  (base unit: kilogram)
    // ──────────────────────────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<string, double> WeightFactors =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["kilogram"]       = 1.0,
            ["gram"]           = 0.001,
            ["milligram"]      = 1e-6,
            ["microgram"]      = 1e-9,
            ["metric_ton"]     = 1_000.0,
            ["pound"]          = 0.45359237,
            ["ounce"]          = 0.028349523125,
            ["stone"]          = 6.35029318,
            ["short_ton"]      = 907.18474,
            ["long_ton"]       = 1_016.0469088,
        };

    // ──────────────────────────────────────────────────────────────────────
    // Volume  (base unit: liter)
    // ──────────────────────────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<string, double> VolumeFactors =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["liter"]          = 1.0,
            ["milliliter"]     = 0.001,
            ["cubic_meter"]    = 1_000.0,
            ["cubic_centimeter"] = 0.001,
            ["gallon_us"]      = 3.785411784,
            ["gallon_uk"]      = 4.54609,
            ["quart_us"]       = 0.946352946,
            ["pint_us"]        = 0.473176473,
            ["cup_us"]         = 0.2365882365,
            ["fluid_ounce_us"] = 0.0295735295625,
            ["tablespoon_us"]  = 0.01478676478125,
            ["teaspoon_us"]    = 0.00492892159375,
        };

    // ──────────────────────────────────────────────────────────────────────
    // Speed  (base unit: meter per second)
    // ──────────────────────────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<string, double> SpeedFactors =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["meter_per_second"]      = 1.0,
            ["kilometer_per_hour"]    = 1.0 / 3.6,
            ["mile_per_hour"]         = 0.44704,
            ["foot_per_second"]       = 0.3048,
            ["knot"]                  = 0.514444,
            ["mach"]                  = 340.29,      // at sea level, 15 °C
        };

    // ──────────────────────────────────────────────────────────────────────
    // Area  (base unit: square meter)
    // ──────────────────────────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<string, double> AreaFactors =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["square_meter"]      = 1.0,
            ["square_kilometer"]  = 1_000_000.0,
            ["square_centimeter"] = 0.0001,
            ["square_millimeter"] = 0.000001,
            ["square_mile"]       = 2_589_988.110336,
            ["square_yard"]       = 0.83612736,
            ["square_foot"]       = 0.09290304,
            ["square_inch"]       = 0.00064516,
            ["acre"]              = 4_046.8564224,
            ["hectare"]           = 10_000.0,
        };

    // ──────────────────────────────────────────────────────────────────────
    // Unit metadata  (for /units discovery endpoints)
    // ──────────────────────────────────────────────────────────────────────
    public static readonly IReadOnlyList<UnitInfo> AllUnits = new List<UnitInfo>
    {
        // Length
        new() { Id = "meter",        DisplayName = "Meter",         Symbol = "m",   Category = "Length" },
        new() { Id = "kilometer",    DisplayName = "Kilometer",     Symbol = "km",  Category = "Length" },
        new() { Id = "centimeter",   DisplayName = "Centimeter",    Symbol = "cm",  Category = "Length" },
        new() { Id = "millimeter",   DisplayName = "Millimeter",    Symbol = "mm",  Category = "Length" },
        new() { Id = "micrometer",   DisplayName = "Micrometer",    Symbol = "μm",  Category = "Length" },
        new() { Id = "nanometer",    DisplayName = "Nanometer",     Symbol = "nm",  Category = "Length" },
        new() { Id = "mile",         DisplayName = "Mile",          Symbol = "mi",  Category = "Length" },
        new() { Id = "yard",         DisplayName = "Yard",          Symbol = "yd",  Category = "Length" },
        new() { Id = "foot",         DisplayName = "Foot",          Symbol = "ft",  Category = "Length" },
        new() { Id = "inch",         DisplayName = "Inch",          Symbol = "in",  Category = "Length" },
        new() { Id = "nautical_mile",DisplayName = "Nautical Mile", Symbol = "nmi", Category = "Length" },

        // Temperature
        new() { Id = "celsius",    DisplayName = "Celsius",    Symbol = "°C", Category = "Temperature" },
        new() { Id = "fahrenheit", DisplayName = "Fahrenheit", Symbol = "°F", Category = "Temperature" },
        new() { Id = "kelvin",     DisplayName = "Kelvin",     Symbol = "K",  Category = "Temperature" },

        // Weight / Mass
        new() { Id = "kilogram",    DisplayName = "Kilogram",    Symbol = "kg",  Category = "Weight" },
        new() { Id = "gram",        DisplayName = "Gram",        Symbol = "g",   Category = "Weight" },
        new() { Id = "milligram",   DisplayName = "Milligram",   Symbol = "mg",  Category = "Weight" },
        new() { Id = "microgram",   DisplayName = "Microgram",   Symbol = "μg",  Category = "Weight" },
        new() { Id = "metric_ton",  DisplayName = "Metric Ton",  Symbol = "t",   Category = "Weight" },
        new() { Id = "pound",       DisplayName = "Pound",       Symbol = "lb",  Category = "Weight" },
        new() { Id = "ounce",       DisplayName = "Ounce",       Symbol = "oz",  Category = "Weight" },
        new() { Id = "stone",       DisplayName = "Stone",       Symbol = "st",  Category = "Weight" },
        new() { Id = "short_ton",   DisplayName = "Short Ton",   Symbol = null,  Category = "Weight" },
        new() { Id = "long_ton",    DisplayName = "Long Ton",    Symbol = null,  Category = "Weight" },

        // Volume
        new() { Id = "liter",            DisplayName = "Liter",             Symbol = "L",   Category = "Volume" },
        new() { Id = "milliliter",       DisplayName = "Milliliter",        Symbol = "mL",  Category = "Volume" },
        new() { Id = "cubic_meter",      DisplayName = "Cubic Meter",       Symbol = "m³",  Category = "Volume" },
        new() { Id = "cubic_centimeter", DisplayName = "Cubic Centimeter",  Symbol = "cm³", Category = "Volume" },
        new() { Id = "gallon_us",        DisplayName = "Gallon (US)",       Symbol = "gal", Category = "Volume" },
        new() { Id = "gallon_uk",        DisplayName = "Gallon (UK)",       Symbol = "gal", Category = "Volume" },
        new() { Id = "quart_us",         DisplayName = "Quart (US)",        Symbol = "qt",  Category = "Volume" },
        new() { Id = "pint_us",          DisplayName = "Pint (US)",         Symbol = "pt",  Category = "Volume" },
        new() { Id = "cup_us",           DisplayName = "Cup (US)",          Symbol = "cup", Category = "Volume" },
        new() { Id = "fluid_ounce_us",   DisplayName = "Fluid Ounce (US)", Symbol = "fl oz", Category = "Volume" },
        new() { Id = "tablespoon_us",    DisplayName = "Tablespoon (US)",   Symbol = "tbsp", Category = "Volume" },
        new() { Id = "teaspoon_us",      DisplayName = "Teaspoon (US)",     Symbol = "tsp",  Category = "Volume" },

        // Speed
        new() { Id = "meter_per_second",   DisplayName = "Meter per Second",     Symbol = "m/s",  Category = "Speed" },
        new() { Id = "kilometer_per_hour", DisplayName = "Kilometer per Hour",   Symbol = "km/h", Category = "Speed" },
        new() { Id = "mile_per_hour",      DisplayName = "Mile per Hour",        Symbol = "mph",  Category = "Speed" },
        new() { Id = "foot_per_second",    DisplayName = "Foot per Second",      Symbol = "ft/s", Category = "Speed" },
        new() { Id = "knot",               DisplayName = "Knot",                 Symbol = "kn",   Category = "Speed" },
        new() { Id = "mach",               DisplayName = "Mach",                 Symbol = "M",    Category = "Speed" },

        // Area
        new() { Id = "square_meter",      DisplayName = "Square Meter",      Symbol = "m²",  Category = "Area" },
        new() { Id = "square_kilometer",  DisplayName = "Square Kilometer",  Symbol = "km²", Category = "Area" },
        new() { Id = "square_centimeter", DisplayName = "Square Centimeter", Symbol = "cm²", Category = "Area" },
        new() { Id = "square_millimeter", DisplayName = "Square Millimeter", Symbol = "mm²", Category = "Area" },
        new() { Id = "square_mile",       DisplayName = "Square Mile",       Symbol = "mi²", Category = "Area" },
        new() { Id = "square_yard",       DisplayName = "Square Yard",       Symbol = "yd²", Category = "Area" },
        new() { Id = "square_foot",       DisplayName = "Square Foot",       Symbol = "ft²", Category = "Area" },
        new() { Id = "square_inch",       DisplayName = "Square Inch",       Symbol = "in²", Category = "Area" },
        new() { Id = "acre",              DisplayName = "Acre",              Symbol = "ac",  Category = "Area" },
        new() { Id = "hectare",           DisplayName = "Hectare",           Symbol = "ha",  Category = "Area" },
    };
}
