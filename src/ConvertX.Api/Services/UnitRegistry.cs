using ConvertX.Api.Data;
using ConvertX.Api.Models;

namespace ConvertX.Api.Services;

/// <inheritdoc />
public sealed class UnitRegistry : IUnitRegistry
{
    private readonly IReadOnlyList<UnitInfo> _units;
    private readonly ILookup<string, UnitInfo> _byCategory;
    private readonly HashSet<string> _unitIds;

    public UnitRegistry()
    {
        _units = UnitDefinitions.AllUnits;
        _byCategory = _units.ToLookup(u => u.Category, StringComparer.OrdinalIgnoreCase);
        _unitIds = new HashSet<string>(_units.Select(u => u.Id), StringComparer.OrdinalIgnoreCase);
    }

    /// <inheritdoc />
    public IReadOnlyList<UnitInfo> GetAllUnits() => _units;

    /// <inheritdoc />
    public IReadOnlyList<UnitInfo> GetUnitsByCategory(string category) =>
        _byCategory[category].ToList();

    /// <inheritdoc />
    public IReadOnlyList<string> GetCategories() =>
        _byCategory.Select(g => g.Key).OrderBy(c => c).ToList();

    /// <inheritdoc />
    public bool IsUnitSupported(string unit) => _unitIds.Contains(unit);
}
