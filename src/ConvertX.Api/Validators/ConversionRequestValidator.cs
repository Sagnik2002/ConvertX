using ConvertX.Api.Models;
using FluentValidation;

namespace ConvertX.Api.Validators;

/// <summary>
/// Validates incoming <see cref="ConversionRequest"/> objects before they reach the service layer.
/// </summary>
public sealed class ConversionRequestValidator : AbstractValidator<ConversionRequest>
{
    public ConversionRequestValidator()
    {
        RuleFor(r => r.FromUnit)
            .NotEmpty()
            .WithMessage("'fromUnit' is required.")
            .MaximumLength(50)
            .WithMessage("'fromUnit' must not exceed 50 characters.");

        RuleFor(r => r.ToUnit)
            .NotEmpty()
            .WithMessage("'toUnit' is required.")
            .MaximumLength(50)
            .WithMessage("'toUnit' must not exceed 50 characters.");

        RuleFor(r => r.Value)
            .Must(v => !double.IsNaN(v) && !double.IsInfinity(v))
            .WithMessage("'value' must be a finite number.");
    }
}
