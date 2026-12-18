
using Microsoft.AspNetCore.Mvc;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Core.Models;

namespace CurrencyConverter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RatesController : ControllerBase
{
    private readonly ICurrencyRatesService _ratesService;

    public RatesController(ICurrencyRatesService ratesService)
    {
        _ratesService = ratesService;
    }

    [HttpGet]
    public async Task<ActionResult<CurrencyRatesDto>> GetRates(
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        try
        {
            var selectedDate = date ??
                DateOnly.FromDateTime(DateTime.Today);

            var rates = await _ratesService.GetRatesAsync(
                selectedDate, cancellationToken);

            return Ok(rates);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
