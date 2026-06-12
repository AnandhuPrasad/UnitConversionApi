using UnitConversionApi.Models;

namespace UnitConversionApi.Services;

public class ConversionService : IConversionService
{
    private readonly Dictionary<string, double> _lengthFactors = new()
    {
        { "meter", 1 },
        { "kilometer", 0.001 },
        { "centimeter", 100 },
        { "feet", 3.28084 },
        { "inch", 39.3701 }
    };

    private readonly Dictionary<string, double> _weightFactors = new()
    {
        { "kilogram", 1 },
        { "gram", 1000 },
        { "pound", 2.20462 }
    };

    public double Convert(ConversionRequest request)
    {
        return request.Category.ToLower() switch
        {
            "length" => ConvertLength(request),
            "weight" => ConvertWeight(request),
            "temperature" => ConvertTemperature(request),
            _ => throw new Exception("Unsupported category")
        };
    }

    private double ConvertLength(ConversionRequest request)
    {
        var from = request.FromUnit.ToLower();
        var to = request.ToUnit.ToLower();

        if (!_lengthFactors.ContainsKey(from) ||
            !_lengthFactors.ContainsKey(to))
        {
            throw new Exception("Invalid length unit");
        }

        double valueInMeters =
            request.Value / _lengthFactors[from];

        double result =
            valueInMeters * _lengthFactors[to];

        return Math.Round(result, 4);
    }

    private double ConvertWeight(ConversionRequest request)
    {
        var from = request.FromUnit.ToLower();
        var to = request.ToUnit.ToLower();

        if (!_weightFactors.ContainsKey(from) ||
            !_weightFactors.ContainsKey(to))
        {
            throw new Exception("Invalid weight unit");
        }

        double valueInKg =
            request.Value / _weightFactors[from];

        double result =
            valueInKg * _weightFactors[to];

        return Math.Round(result, 4);
    }

    private double ConvertTemperature(ConversionRequest request)
    {
        var from = request.FromUnit.ToLower();
        var to = request.ToUnit.ToLower();

        if (from == to)
            return request.Value;

        if (from == "celsius" && to == "fahrenheit")
            return Math.Round((request.Value * 9 / 5) + 32, 4);

        if (from == "fahrenheit" && to == "celsius")
            return Math.Round((request.Value - 32) * 5 / 9, 4);

        if (from == "celsius" && to == "kelvin")
            return Math.Round(request.Value + 273.15, 4);

        if (from == "kelvin" && to == "celsius")
            return Math.Round(request.Value - 273.15, 4);

        if (from == "fahrenheit" && to == "kelvin")
            return Math.Round((request.Value - 32) * 5 / 9 + 273.15, 4);

        if (from == "kelvin" && to == "fahrenheit")
            return Math.Round((request.Value - 273.15) * 9 / 5 + 32, 4);

        throw new Exception("Invalid temperature conversion");
    }
}