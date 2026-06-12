using ConvertX.Api.Models;
using ConvertX.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConvertX.Api.Controllers;

/// <summary>
/// Provides discovery of all supported units and categories.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public sealed class UnitsController : ControllerBase
{
    private readonly IUnitRegistry _registry;

    public UnitsController(IUnitRegistry registry)
    {
        _registry = registry;
    }

    /// <summary>
    /// Returns all supported units grouped by category.
    /// </summary>
    /// <response code="200">A dictionary of category → list of units.</response>
    [HttpGet]
    [ProducesResponseType(typeof(Dictionary<string, IEnumerable<UnitInfo>>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var grouped = _registry
            .GetAllUnits()
            .GroupBy(u => u.Category)
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g => g.AsEnumerable());

        return Ok(grouped);
    }

    /// <summary>
    /// Returns all supported units within a specific category.
    /// </summary>
    /// <param name="category">Category name, e.g. "length", "temperature", "weight".</param>
    /// <response code="200">A list of units in the specified category.</response>
    /// <response code="404">If the category does not exist.</response>
    [HttpGet("{category}")]
    [ProducesResponseType(typeof(IEnumerable<UnitInfo>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetByCategory(string category)
    {
        var units = _registry.GetUnitsByCategory(category);

        if (units.Count == 0)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Category Not Found",
                detail: $"No units found for category '{category}'. " +
                        $"Available categories: {string.Join(", ", _registry.GetCategories())}.");
        }

        return Ok(units);
    }

    /// <summary>
    /// Returns a list of all supported category names.
    /// </summary>
    /// <response code="200">A list of category names.</response>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public IActionResult GetCategories()
    {
        return Ok(_registry.GetCategories());
    }
}
