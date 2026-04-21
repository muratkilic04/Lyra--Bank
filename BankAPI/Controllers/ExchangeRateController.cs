using BankAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExchangeRateController : ControllerBase
{
    private readonly ExchangeRateService _exchangeRateService;

    public ExchangeRateController(ExchangeRateService exchangeRateService)
    {
        _exchangeRateService = exchangeRateService;
    }

    // GET api/exchangerate (no auth required - public data)
    [HttpGet]
    public async Task<IActionResult> GetRates()
    {
        var result = await _exchangeRateService.GetExchangeRates();
        return Ok(result);
    }
}
