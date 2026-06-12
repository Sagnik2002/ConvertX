using ConvertX.Api.Converters;
using ConvertX.Api.Models;
using ConvertX.Api.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace ConvertX.Api.Tests.Services;

public sealed class ConversionServiceTests
{
    // ── Temperature ──────────────────────────────────────────────────────────

    [Theory]
    [InlineData(0,   "celsius",    "fahrenheit", 32.0)]
    [InlineData(100, "celsius",    "fahrenheit", 212.0)]
    [InlineData(32,  "fahrenheit", "celsius",    0.0)]
    [InlineData(0,   "kelvin",     "celsius",    -273.15)]
    [InlineData(273.15, "kelvin",  "celsius",    0.0)]
    [InlineData(0,   "celsius",    "kelvin",     273.15)]
    public void Convert_Temperature_ReturnsExpectedValue(
        double value, string from, string to, double expected)
    {
        var service = BuildService();
        var result  = service.Convert(new ConversionRequest { Value = value, FromUnit = from, ToUnit = to });
        result.OutputValue.Should().BeApproximately(expected, precision: 0.001);
        result.Category.Should().Be("Temperature");
    }

    // ── Length ───────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1,    "kilometer", "meter",  1000.0)]
    [InlineData(1,    "meter",     "foot",   3.28084)]
    [InlineData(1,    "mile",      "meter",  1609.344)]
    [InlineData(12,   "inch",      "foot",   1.0)]
    [InlineData(1000, "meter",     "kilometer", 1.0)]
    public void Convert_Length_ReturnsExpectedValue(
        double value, string from, string to, double expected)
    {
        var service = BuildService();
        var result  = service.Convert(new ConversionRequest { Value = value, FromUnit = from, ToUnit = to });
        result.OutputValue.Should().BeApproximately(expected, precision: 0.0001);
        result.Category.Should().Be("Length");
    }

    // ── Weight ───────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1,    "kilogram", "pound",    2.20462)]
    [InlineData(1,    "pound",    "kilogram", 0.453592)]
    [InlineData(1000, "gram",     "kilogram", 1.0)]
    [InlineData(1,    "metric_ton", "kilogram", 1000.0)]
    public void Convert_Weight_ReturnsExpectedValue(
        double value, string from, string to, double expected)
    {
        var service = BuildService();
        var result  = service.Convert(new ConversionRequest { Value = value, FromUnit = from, ToUnit = to });
        result.OutputValue.Should().BeApproximately(expected, precision: 0.0001);
        result.Category.Should().Be("Weight");
    }

    // ── Volume ───────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1,  "liter",     "milliliter",  1000.0)]
    [InlineData(1,  "gallon_us", "liter",       3.78541)]
    [InlineData(1,  "cubic_meter", "liter",     1000.0)]
    public void Convert_Volume_ReturnsExpectedValue(
        double value, string from, string to, double expected)
    {
        var service = BuildService();
        var result  = service.Convert(new ConversionRequest { Value = value, FromUnit = from, ToUnit = to });
        result.OutputValue.Should().BeApproximately(expected, precision: 0.0001);
        result.Category.Should().Be("Volume");
    }

    // ── Speed ────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1,   "kilometer_per_hour", "meter_per_second", 0.27778)]
    [InlineData(60,  "mile_per_hour",      "kilometer_per_hour", 96.5606)]
    public void Convert_Speed_ReturnsExpectedValue(
        double value, string from, string to, double expected)
    {
        var service = BuildService();
        var result  = service.Convert(new ConversionRequest { Value = value, FromUnit = from, ToUnit = to });
        result.OutputValue.Should().BeApproximately(expected, precision: 0.001);
        result.Category.Should().Be("Speed");
    }

    // ── Area ─────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1,  "hectare", "square_meter", 10_000.0)]
    [InlineData(1,  "acre",    "square_meter", 4046.8564)]
    public void Convert_Area_ReturnsExpectedValue(
        double value, string from, string to, double expected)
    {
        var service = BuildService();
        var result  = service.Convert(new ConversionRequest { Value = value, FromUnit = from, ToUnit = to });
        result.OutputValue.Should().BeApproximately(expected, precision: 0.01);
        result.Category.Should().Be("Area");
    }

    // ── Same-unit pass-through ────────────────────────────────────────────────

    [Fact]
    public void Convert_SameUnit_ReturnsSameValue()
    {
        var service = BuildService();
        var result  = service.Convert(new ConversionRequest { Value = 42.5, FromUnit = "meter", ToUnit = "meter" });
        result.OutputValue.Should().Be(42.5);
    }

    // ── Unknown unit ──────────────────────────────────────────────────────────

    [Fact]
    public void Convert_UnknownFromUnit_ThrowsArgumentException()
    {
        var service = BuildService();
        var action  = () => service.Convert(new ConversionRequest { Value = 1, FromUnit = "parsec", ToUnit = "meter" });
        action.Should().Throw<ArgumentException>().WithMessage("*parsec*");
    }

    [Fact]
    public void Convert_UnknownToUnit_ThrowsArgumentException()
    {
        var service = BuildService();
        var action  = () => service.Convert(new ConversionRequest { Value = 1, FromUnit = "meter", ToUnit = "parsec" });
        action.Should().Throw<ArgumentException>().WithMessage("*parsec*");
    }

    // ── Cross-category ────────────────────────────────────────────────────────

    [Fact]
    public void Convert_CrossCategory_ThrowsArgumentException()
    {
        var service = BuildService();
        var action  = () => service.Convert(new ConversionRequest { Value = 1, FromUnit = "meter", ToUnit = "kilogram" });
        action.Should().Throw<ArgumentException>().WithMessage("*same category*");
    }

    // ── Below absolute zero ───────────────────────────────────────────────────

    [Fact]
    public void Convert_BelowAbsoluteZero_ThrowsArgumentOutOfRangeException()
    {
        var service = BuildService();
        var action  = () => service.Convert(new ConversionRequest { Value = -300, FromUnit = "celsius", ToUnit = "fahrenheit" });
        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ── Case insensitivity ────────────────────────────────────────────────────

    [Fact]
    public void Convert_UnitNamesAreCaseInsensitive()
    {
        var service = BuildService();
        var result  = service.Convert(new ConversionRequest { Value = 0, FromUnit = "CELSIUS", ToUnit = "Fahrenheit" });
        result.OutputValue.Should().BeApproximately(32.0, 0.001);
    }

    // ── Builder ───────────────────────────────────────────────────────────────

    private static ConversionService BuildService()
    {
        var converters = new IUnitConverter[]
        {
            new TemperatureUnitConverter(),
            new LinearUnitConverter("Length",  Data.UnitDefinitions.LengthFactors),
            new LinearUnitConverter("Weight",  Data.UnitDefinitions.WeightFactors),
            new LinearUnitConverter("Volume",  Data.UnitDefinitions.VolumeFactors),
            new LinearUnitConverter("Speed",   Data.UnitDefinitions.SpeedFactors),
            new LinearUnitConverter("Area",    Data.UnitDefinitions.AreaFactors),
        };
        return new ConversionService(converters);
    }
}
