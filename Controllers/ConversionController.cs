using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Models;
using UnitConversionApi.Services;

namespace UnitConversionApi.Controllers;

[ApiController]
[Route("api/conversions")]
public class ConversionController : ControllerBase
{
    private readonly ConversionService _conversionService;

    public ConversionController(
        ConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    [HttpPost]
    public IActionResult Convert(
        [FromBody] ConversionRequest request)
    {
        try
        {
            var result = _conversionService.Convert(
                request.Value,
                request.FromUnit,
                request.ToUnit);

            return Ok(new ConversionResponse
            {
                OriginalValue = request.Value,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                ConvertedValue = result
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                Error = ex.Message
            });
        }
    }
}