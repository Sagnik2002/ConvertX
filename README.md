# ConvertX — Unit Conversion API

A production-ready RESTful API for converting numerical values between different units of measurement. Built with ASP.NET Core 8, following clean architecture principles and team-development best practices.

## Features

- 🔄 **Convert** values between units across 6 categories
- 📋 **Discover** all supported units and categories via dedicated endpoints
- ✅ **Validation** with clear, descriptive error messages (RFC 7807 ProblemDetails)
- 📖 **Swagger UI** for interactive API exploration
- 📊 **Structured logging** with Serilog (console + rolling file)

### Supported Categories & Units

| Category    | Example Units                                              |
|-------------|-------------------------------------------------------------|
| Length      | meter, kilometer, mile, foot, inch, yard, nanometer…       |
| Temperature | celsius, fahrenheit, kelvin                                 |
| Weight/Mass | kilogram, gram, pound, ounce, metric_ton, stone…           |
| Volume      | liter, gallon_us, cubic_meter, milliliter, pint_us…        |
| Speed       | meter_per_second, kilometer_per_hour, mile_per_hour, knot… |
| Area        | square_meter, hectare, acre, square_foot, square_mile…      |

> See `GET /api/v1/units` or `GET /api/v1/units/categories` for the full list.

---

## Running Locally

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (8.0.x)
- Git

### Steps

```bash
# 1. Clone the repository
git clone <your-repo-url>
cd ConvertX

# 2. Restore dependencies and build
dotnet build

# 3. Run the API
dotnet run --project src/ConvertX.Api

# 4. Open Swagger UI in your browser
#    The URL is printed in the console, typically:
open http://localhost:5000
# or
start http://localhost:5000
```

The Swagger UI opens at the root URL (`/`) in the Development environment.

### Running Tests

```bash
dotnet test
```

This runs all unit tests and integration tests. A summary is printed to the console.

---

## API Endpoints

### Convert a Value

```http
POST /api/v1/conversions
Content-Type: application/json

{
  "value": 100,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit"
}
```

**Response `200 OK`:**

```json
{
  "inputValue": 100,
  "fromUnit": "celsius",
  "outputValue": 212,
  "toUnit": "fahrenheit",
  "category": "Temperature"
}
```

### List All Units (Grouped by Category)

```http
GET /api/v1/units
```

### List Units in a Specific Category

```http
GET /api/v1/units/length
GET /api/v1/units/temperature
GET /api/v1/units/weight
```

### List All Category Names

```http
GET /api/v1/units/categories
```

---

## Project Structure

```
ConvertX/
├── src/
│   └── ConvertX.Api/
│       ├── Controllers/        # HTTP endpoints (thin, delegate to services)
│       ├── Converters/         # Conversion strategy implementations
│       ├── Data/               # Unit definitions (factors, metadata)
│       ├── Extensions/         # DI registration helpers
│       ├── Middleware/         # Global exception handling
│       ├── Models/             # Request/response/info records
│       ├── Services/           # Business logic interfaces and implementations
│       └── Validators/         # FluentValidation validators
└── tests/
    └── ConvertX.Api.Tests/
        ├── Controllers/        # Integration tests (WebApplicationFactory)
        └── Services/           # Unit tests (no HTTP stack)
```

---

## Design Decisions & Trade-offs

### Strategy Pattern for Converters

Each unit category is handled by an `IUnitConverter` implementation registered in the DI container. The `ConversionService` resolves the correct converter at runtime. Adding a new category requires:
1. Adding factors to `UnitDefinitions.cs`
2. Registering a `LinearUnitConverter` in `ServiceCollectionExtensions.cs`

No existing code changes are required.

### Linear vs. Non-Linear Conversions

Most units have a purely multiplicative relationship to a base unit (metres, kilograms, litres). These are handled by `LinearUnitConverter` using a single factor table.

Temperature is an exception (Celsius and Fahrenheit have non-zero offsets). `TemperatureUnitConverter` uses explicit formula pairs via a Kelvin intermediate, which is the canonical thermodynamic approach.

### Hardcoded Data (Current Version)

Unit definitions are stored in `UnitDefinitions.cs` as static dictionaries. This keeps the service simple and dependency-free. When the system needs to support dynamically managed units (hundreds, team-editable), the `IUnitRegistry` and `IUnitConverter` interfaces allow the data source to be swapped for a database-backed implementation without changing any controller or service code.

### API Versioning

The API is versioned from day one (`/api/v1/`). A future v2 can be introduced alongside v1 without breaking existing clients.

### RFC 7807 Problem Details

All error responses follow the [Problem Details](https://datatracker.ietf.org/doc/html/rfc7807) standard so API consumers get machine-readable, consistent error shapes.

### Absolute Zero Guard

Converting to a temperature below 0 K is physically impossible. The API returns HTTP 422 Unprocessable Entity in this case (the value is syntactically valid but semantically impossible), keeping HTTP semantics accurate.

---

## Configuration

| File | Purpose |
|------|---------|
| `appsettings.json` | Base configuration (all environments) |
| `appsettings.Development.json` | Development overrides (verbose logging) |
| `global.json` | Pins the .NET SDK version for consistent builds |
| `.editorconfig` | Code style rules shared across editors/IDEs |

---

## Dependencies

| Package | Purpose |
|---------|---------|
| `FluentValidation.AspNetCore` | Request model validation |
| `Swashbuckle.AspNetCore` | OpenAPI/Swagger documentation |
| `Serilog.AspNetCore` | Structured logging |
| `xUnit` | Test framework |
| `FluentAssertions` | Readable test assertions |
| `Moq` | Mocking in unit tests |
| `Microsoft.AspNetCore.Mvc.Testing` | Integration test host |
