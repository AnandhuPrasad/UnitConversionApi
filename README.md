Unit Conversion API

A simple ASP.NET Core Web API for converting values between different units of measurement.

This project was created as part of a technical assessment and focuses on clean code, maintainability, and ease of extension.

Supported Conversions
Length
Meter
Kilometer
Centimeter
Feet
Inch
Weight
Kilogram
Gram
Pound
Temperature
Celsius
Fahrenheit
Kelvin
Getting Started
Prerequisites
.NET SDK 8 or later
Run the application

Clone the repository and navigate to the project folder.

dotnet restore
dotnet run

Once the application starts, open Swagger in your browser using the URL displayed in the console.

Example:

http://localhost:5115/swagger
Example Request

POST /api/conversion/convert

{
  "category": "Length",
  "fromUnit": "Meter",
  "toUnit": "Feet",
  "value": 10
}
Example Response
{
  "result": 32.8084
}
Project Structure
Controllers/
    ConversionController.cs

Models/
    ConversionRequest.cs
    ConversionResponse.cs

Services/
    IConversionService.cs
    ConversionService.cs
Design Notes

I kept the solution simple while making it easy to extend.

For length and weight conversions, units are stored in dictionaries rather than using multiple conditional statements. This makes it straightforward to add new units in the future with minimal code changes.

The conversion logic is separated into a service layer and registered through dependency injection, keeping the controller focused on handling HTTP requests and responses.

Swagger has been enabled to make testing and exploring the API easier.

Possible Improvements

If this were a production application, I would consider:

Adding unit tests
Implementing global exception handling middleware
Moving conversion data to a database or configuration source
Adding API versioning
Supporting additional conversion categories
Author

Anandhu Prasad