# Unit Conversion API

A production-ready .NET 8 Web API for converting values between different units of measurement.

## Features

- RESTful API design
- Standardized API response format
- Global exception handling
- Request validation with data annotations
- Request logging with performance monitoring
- Swagger/OpenAPI documentation
- CORS support
- 11 unit categories with 70+ units

## Project Structure

```
UnitConversionApi/
├── UnitConversionApi/           # Web API Layer
│   ├── Controllers/             # API endpoints
│   ├── Filters/                 # Exception, Validation, Logging filters
│   └── Program.cs               # Application configuration
├── UnitConversionBusiness/      # Business Logic Layer
│   ├── Interfaces/              # Service contracts
│   └── Services/                # Service implementations
├── ClassLibrary1 (Models)/      # Unit definitions and constants
└── ClassLibrary2 (DTOS)/        # Request/Response DTOs
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- Visual Studio 2022 / VS Code / Rider

### Run the API

```bash
cd UnitConversionApi
dotnet run
```

The API will start at `https://localhost:5001` or `http://localhost:5000`

## API Endpoints

### Convert Units

```
GET /api/UnitConversion/convert
```

**Query Parameters:**

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `category` | string | Yes | Category of units (e.g., length, weight, temperature) |
| `fromUnit` | string | Yes | Source unit |
| `toUnit` | string | Yes | Target unit |
| `value` | double | Yes | Value to convert |

**Example Request:**

```
GET /api/UnitConversion/convert?category=length&fromUnit=meter&toUnit=kilometer&value=1000
```

**Example Response:**

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Conversion completed successfully.",
  "data": {
    "category": "length",
    "fromUnit": "meter",
    "toUnit": "kilometer",
    "originalValue": 1000,
    "convertedValue": 1,
    "formula": "1000 meter = 1 kilometer"
  },
  "errors": null,
  "traceId": "0HN4ABC123",
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### Get All Categories

```
GET /api/UnitConversion/categories
```

**Example Response:**

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Categories retrieved successfully.",
  "data": ["length", "weight", "time", "area", "volume", "speed", "pressure", "energy", "power", "datasize", "temperature"]
}
```

### Get Units for Category

```
GET /api/UnitConversion/categories/{category}/units
```

**Example Request:**

```
GET /api/UnitConversion/categories/length/units
```

**Example Response:**

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Units for category 'length' retrieved successfully.",
  "data": ["meter", "kilometer", "centimeter", "millimeter", "foot", "inch", "yard", "mile"]
}
```

## Supported Categories and Units

### Length
| Unit | Factor (to meter) |
|------|------------------|
| meter | 1 |
| kilometer | 1000 |
| centimeter | 0.01 |
| millimeter | 0.001 |
| micrometer | 0.000001 |
| nanometer | 0.000000001 |
| foot | 0.3048 |
| inch | 0.0254 |
| yard | 0.9144 |
| mile | 1609.344 |

### Weight
| Unit | Factor (to kilogram) |
|------|---------------------|
| kilogram | 1 |
| gram | 0.001 |
| milligram | 0.000001 |
| microgram | 0.000000001 |
| tonne | 1000 |
| pound | 0.45359237 |
| ounce | 0.028349523125 |

### Temperature
| Unit | Conversion |
|------|------------|
| celsius | Formula-based |
| fahrenheit | Formula-based |
| kelvin | Formula-based |

**Temperature Examples:**
- 0°C = 32°F = 273.15K
- 100°C = 212°F = 373.15K

### Time
| Unit | Factor (to second) |
|------|-------------------|
| second | 1 |
| minute | 60 |
| hour | 3600 |
| day | 86400 |
| week | 604800 |

### Area
| Unit | Factor (to square meter) |
|------|-------------------------|
| squaremeter | 1 |
| squarekilometer | 1000000 |
| squarecentimeter | 0.0001 |
| squarefoot | 0.09290304 |
| squareinch | 0.00064516 |
| acre | 4046.8564224 |
| hectare | 10000 |

### Volume
| Unit | Factor (to liter) |
|------|------------------|
| liter | 1 |
| milliliter | 0.001 |
| cubicmeter | 1000 |
| cubiccentimeter | 0.001 |
| gallon | 3.785411784 |
| quart | 0.946352946 |
| pint | 0.473176473 |

### Speed
| Unit | Factor (to m/s) |
|------|----------------|
| meterpersecond | 1 |
| kilometerperhour | 0.2777777778 |
| mileperhour | 0.44704 |
| footpersecond | 0.3048 |
| knot | 0.514444 |

### Pressure
| Unit | Factor (to pascal) |
|------|-------------------|
| pascal | 1 |
| kilopascal | 1000 |
| bar | 100000 |
| psi | 6894.757293 |
| atmosphere | 101325 |

### Energy
| Unit | Factor (to joule) |
|------|------------------|
| joule | 1 |
| kilojoule | 1000 |
| calorie | 4.184 |
| kilocalorie | 4184 |
| watthour | 3600 |
| kilowatthour | 3600000 |

### Power
| Unit | Factor (to watt) |
|------|-----------------|
| watt | 1 |
| kilowatt | 1000 |
| megawatt | 1000000 |
| horsepower | 745.699872 |

### Data Size
| Unit | Factor (to byte) |
|------|-----------------|
| byte | 1 |
| kilobyte | 1024 |
| megabyte | 1048576 |
| gigabyte | 1073741824 |
| terabyte | 1099511627776 |

## Example API Calls

### Length Conversion
```bash
# Convert 5 miles to kilometers
curl "http://localhost:5000/api/UnitConversion/convert?category=length&fromunit=mile&tounit=kilometer&value=5"
```

### Weight Conversion
```bash
# Convert 150 pounds to kilograms
curl "http://localhost:5000/api/UnitConversion/convert?category=weight&fromunit=pound&tounit=kilogram&value=150"
```

### Temperature Conversion
```bash
# Convert 98.6°F to Celsius (body temperature)
curl "http://localhost:5000/api/UnitConversion/convert?category=temperature&fromunit=fahrenheit&tounit=celsius&value=98.6"
```

### Data Size Conversion
```bash
# Convert 2 gigabytes to megabytes
curl "http://localhost:5000/api/UnitConversion/convert?category=datasize&fromunit=gigabyte&tounit=megabyte&value=2"
```

## Error Handling

| Status Code | Description |
|-------------|-------------|
| 200 | Conversion successful |
| 400 | Invalid category or unit |
| 500 | Internal server error |

## Swagger UI

Access Swagger documentation at:
```
https://localhost:5001/swagger
```
