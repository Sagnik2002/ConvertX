using ConvertX.Api.Models;
using ConvertX.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ConvertX.Api.Controllers;

/// <summary>
/// Handles unit conversion requests.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public sealed class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly IValidator<ConversionRequest> _validator;
    private readonly ILogger<ConversionsController> _logger;

    public ConversionsController(
        IConversionService conversionService,
        IValidator<ConversionRequest> validator,
        ILogger<ConversionsController> logger)
    {
        _conversionService = conversionService;
        _validator         = validator;
        _logger            = logger;
    }

    /// <summary>
    /// Converts a numerical value from one unit to another.
    /// </summary>
    /// <param name="request">The conversion parameters.</param>
    /// <returns>The converted value with full metadata.</returns>
    /// <remarks>
    /// Sample request:
    ///
    ///     POST /api/v1/conversions
    ///     {
    ///         "value": 100,
    ///         "fromUnit": "celsius",
    ///         "toUnit": "fahrenheit"
    ///     }
    ///
    /// Sample response:
    ///
    ///     {
    ///         "inputValue": 100,
    ///         "fromUnit": "celsius",
    ///         "outputValue": 212,
    ///         "toUnit": "fahrenheit",
    ///         "category": "Temperature"
    ///     }
    ///
    /// </remarks>
    /// <response code="200">Returns the conversion result.</response>
    /// <response code="400">If the request is invalid or the units are incompatible.</response>
    /// <response code="422">If the value is physically impossible (e.g. below absolute zero).</response>
    [HttpPost]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public IActionResult Convert([FromBody] ConversionRequest request)
    {
        var validation = _validator.Validate(request);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            return ValidationProblem(new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title  = "Validation failed",
            });
        }

        _logger.LogInformation(
            "Converting {Value} from {FromUnit} to {ToUnit}",
            request.Value, request.FromUnit, request.ToUnit);

        var result = _conversionService.Convert(request);
        return Ok(result);
    }
}
