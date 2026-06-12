# Unit Conversion API

## Overview

A RESTful ASP.NET Core Web API that converts numerical values between units of measurement.

Supported conversion categories:

* Length
* Temperature
* Weight / Mass

The solution is designed to be extensible and can be expanded to support additional conversion categories and units in the future.

## Technologies

* ASP.NET Core
* C#
* Swagger / OpenAPI
* Dependency Injection

## Running Locally

### Prerequisites

* .NET SDK

### Run

```bash
dotnet restore
dotnet run
```

### Swagger

Navigate to:

http://localhost:5081/swagger

## Example Request

POST /api/conversions

```json
{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "foot"
}
```

## Example Response

```json
{
  "originalValue": 100,
  "fromUnit": "meter",
  "toUnit": "foot",
  "convertedValue": 328.084
}
```

## Design Decisions

* Dependency Injection is used for converter registration.
* Separate converter implementations are used for each conversion category.
* The architecture allows additional units and conversion categories to be added with minimal changes.
* Swagger is included for API exploration and testing.

## Future Improvements

* Database-backed unit definitions
* Additional unit categories
* Automated testing
* API versioning
* Logging and monitoring
