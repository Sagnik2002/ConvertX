using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ConvertX.Api.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ConvertX.Api.Tests.Controllers;

/// <summary>
/// Integration tests that exercise the full HTTP pipeline using WebApplicationFactory.
/// </summary>
public sealed class ConversionsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public ConversionsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostConversion_ValidRequest_Returns200WithResult()
    {
        var payload = new { value = 0, fromUnit = "celsius", toUnit = "fahrenheit" };
        var response = await _client.PostAsJsonAsync("/api/v1/conversions", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ConversionResponse>(JsonOpts);
        result.Should().NotBeNull();
        result!.OutputValue.Should().BeApproximately(32.0, 0.001);
        result.Category.Should().Be("Temperature");
    }

    [Fact]
    public async Task PostConversion_EmptyFromUnit_Returns400()
    {
        var payload = new { value = 1, fromUnit = "", toUnit = "meter" };
        var response = await _client.PostAsJsonAsync("/api/v1/conversions", payload);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostConversion_UnknownUnit_Returns400()
    {
        var payload = new { value = 1, fromUnit = "parsec", toUnit = "meter" };
        var response = await _client.PostAsJsonAsync("/api/v1/conversions", payload);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostConversion_CrossCategory_Returns400()
    {
        var payload = new { value = 1, fromUnit = "meter", toUnit = "kilogram" };
        var response = await _client.PostAsJsonAsync("/api/v1/conversions", payload);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostConversion_BelowAbsoluteZero_Returns422()
    {
        var payload = new { value = -300, fromUnit = "celsius", toUnit = "fahrenheit" };
        var response = await _client.PostAsJsonAsync("/api/v1/conversions", payload);
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task GetUnits_Returns200WithGroupedUnits()
    {
        var response = await _client.GetAsync("/api/v1/units");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("Length");
        body.Should().Contain("Temperature");
        body.Should().Contain("Weight");
    }

    [Fact]
    public async Task GetUnitsByCategory_ValidCategory_Returns200()
    {
        var response = await _client.GetAsync("/api/v1/units/length");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("meter");
    }

    [Fact]
    public async Task GetUnitsByCategory_UnknownCategory_Returns404()
    {
        var response = await _client.GetAsync("/api/v1/units/unicorn");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetCategories_Returns200WithListOfCategories()
    {
        var response = await _client.GetAsync("/api/v1/units/categories");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.Content.ReadFromJsonAsync<List<string>>(JsonOpts);
        categories.Should().Contain("Temperature");
        categories.Should().Contain("Length");
    }
}
