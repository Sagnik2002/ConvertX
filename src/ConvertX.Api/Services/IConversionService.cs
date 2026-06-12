using ConvertX.Api.Models;

namespace ConvertX.Api.Services;

/// <summary>
/// Contract for the core conversion operation.
/// </summary>
public interface IConversionService
{
    /// <summary>
    /// Converts the value in <paramref name="request"/> from its source unit to the target unit.
    /// </summary>
    /// <returns>A <see cref="ConversionResponse"/> containing the result and metadata.</returns>
    /// <exception cref="ArgumentException">Thrown when units are unknown or incompatible.</exception>
    ConversionResponse Convert(ConversionRequest request);
}
