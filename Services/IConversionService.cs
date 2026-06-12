using UnitConversionApi.Models;

namespace UnitConversionApi.Services;

public interface IConversionService
{
    double Convert(ConversionRequest request);
}