using BankAPI.Helpers;
using BankAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CardController : ControllerBase
{
    private readonly CardService _cardService;

    public CardController(CardService cardService)
    {
        _cardService = cardService;
    }

    // GET api/card
    [HttpGet]
    public async Task<IActionResult> GetCards()
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _cardService.GetUserCards(userId);
        return Ok(result);
    }
}
