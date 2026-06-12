using ConvertX.Api.Converters;
using ConvertX.Api.Data;
using ConvertX.Api.Services;
using ConvertX.Api.Validators;
using FluentValidation;
using Microsoft.OpenApi.Models;

namespace ConvertX.Api.Extensions;

/// <summary>
/// Extension methods for <see cref="IServiceCollection"/> to keep Program.cs clean.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Registers all application services into the DI container.</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register all converter strategies
        services.AddSingleton<IUnitConverter, TemperatureUnitConverter>();
        services.AddSingleton<IUnitConverter>(_ =>
            new LinearUnitConverter("Length", UnitDefinitions.LengthFactors));
        services.AddSingleton<IUnitConverter>(_ =>
            new LinearUnitConverter("Weight", UnitDefinitions.WeightFactors));
        services.AddSingleton<IUnitConverter>(_ =>
            new LinearUnitConverter("Volume", UnitDefinitions.VolumeFactors));
        services.AddSingleton<IUnitConverter>(_ =>
            new LinearUnitConverter("Speed", UnitDefinitions.SpeedFactors));
        services.AddSingleton<IUnitConverter>(_ =>
            new LinearUnitConverter("Area", UnitDefinitions.AreaFactors));

        services.AddSingleton<IConversionService, ConversionService>();
        services.AddSingleton<IUnitRegistry, UnitRegistry>();

        return services;
    }

    /// <summary>Registers FluentValidation validators.</summary>
    public static IServiceCollection AddValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<ConversionRequestValidator>();
        return services;
    }

    /// <summary>Configures Swagger/OpenAPI with full metadata.</summary>
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title       = "ConvertX — Unit Conversion API",
                Version     = "v1",
                Description = "A RESTful API for converting numerical values between different units of measurement. " +
                              "Supports Length, Temperature, Weight, Volume, Speed, and Area.",
                Contact = new OpenApiContact
                {
                    Name  = "ConvertX API Team",
                    Email = "api@convertx.dev",
                },
                License = new OpenApiLicense
                {
                    Name = "MIT",
                    Url  = new Uri("https://opensource.org/licenses/MIT"),
                },
            });

            // Include XML comments from the assembly
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);
        });

        return services;
    }
}
