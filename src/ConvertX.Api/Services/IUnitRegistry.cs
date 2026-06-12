using ConvertX.Api.Models;

namespace ConvertX.Api.Services;

/// <summary>
/// Contract for the unit registry — provides unit discovery capabilities.
/// </summary>
public interface IUnitRegistry
{
    /// <summary>Returns all supported units across all categories.</summary>
    IReadOnlyList<UnitInfo> GetAllUnits();

    /// <summary>Returns all supported units within a specific category (case-insensitive).</summary>
    IReadOnlyList<UnitInfo> GetUnitsByCategory(string category);

    /// <summary>Returns all distinct category names.</summary>
    IReadOnlyList<string> GetCategories();

    /// <summary>Checks whether a unit identifier is supported (case-insensitive).</summary>
    bool IsUnitSupported(string unit);
}
