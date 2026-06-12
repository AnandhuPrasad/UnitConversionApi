using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Models;
using UnitConversionApi.Services;

namespace UnitConversionApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _conversionService;

    public ConversionController(IConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    [HttpPost("convert")]
public IActionResult Convert([FromBody] ConversionRequest request)
{
    try
    {
        if (string.IsNullOrWhiteSpace(request.Category))
            return BadRequest("Category is required");

        if (string.IsNullOrWhiteSpace(request.FromUnit))
            return BadRequest("FromUnit is required");

        if (string.IsNullOrWhiteSpace(request.ToUnit))
            return BadRequest("ToUnit is required");

        var result = _conversionService.Convert(request);

        return Ok(new ConversionResponse
        {
            Result = result
        });
    }
    catch (Exception ex)
    {
        return BadRequest(ex.Message);
    }
}
}