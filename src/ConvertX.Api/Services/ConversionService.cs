using ConvertX.Api.Converters;
using ConvertX.Api.Models;

namespace ConvertX.Api.Services;

/// <inheritdoc />
public sealed class ConversionService : IConversionService
{
    private readonly IReadOnlyList<IUnitConverter> _converters;

    public ConversionService(IEnumerable<IUnitConverter> converters)
    {
        _converters = converters.ToList();
    }

    /// <inheritdoc />
    public ConversionResponse Convert(ConversionRequest request)
    {
        var fromUnit = request.FromUnit.Trim();
        var toUnit   = request.ToUnit.Trim();

        // Fast path: same unit
        if (fromUnit.Equals(toUnit, StringComparison.OrdinalIgnoreCase))
        {
            var category = FindConverter(fromUnit)?.Category ?? string.Empty;
            return BuildResponse(request, request.Value, fromUnit, toUnit, category);
        }

        var fromConverter = FindConverter(fromUnit)
            ?? throw new ArgumentException($"Unit '{fromUnit}' is not recognised.", nameof(request));

        var toConverter = FindConverter(toUnit)
            ?? throw new ArgumentException($"Unit '{toUnit}' is not recognised.", nameof(request));

        if (!fromConverter.Category.Equals(toConverter.Category, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                $"Cannot convert between '{fromUnit}' ({fromConverter.Category}) " +
                $"and '{toUnit}' ({toConverter.Category}). Units must belong to the same category.");
        }

        var result = fromConverter.Convert(request.Value, fromUnit, toUnit);
        return BuildResponse(request, result, fromUnit, toUnit, fromConverter.Category);
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private IUnitConverter? FindConverter(string unit) =>
        _converters.FirstOrDefault(c => c.SupportsUnit(unit));

    private static ConversionResponse BuildResponse(
        ConversionRequest request,
        double result,
        string fromUnit,
        string toUnit,
        string category) =>
        new()
        {
            InputValue  = request.Value,
            FromUnit    = fromUnit,
            OutputValue = result,
            ToUnit      = toUnit,
            Category    = category,
        };
}
