using BankAPI.DTOs;
using BankAPI.Helpers;
using BankAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransferController : ControllerBase
{
    private readonly TransferService _transferService;

    public TransferController(TransferService transferService)
    {
        _transferService = transferService;
    }

    // POST api/transfer
    [HttpPost]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _transferService.Transfer(userId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // GET api/transfer/history/{accountId}
    [HttpGet("history/{accountId}")]
    public async Task<IActionResult> GetTransactions(int accountId)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _transferService.GetTransactions(userId, accountId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // GET api/transfer/all
    [HttpGet("all")]
    public async Task<IActionResult> GetAllTransactions([FromQuery] int count = 20)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _transferService.GetAllUserTransactions(userId, count);
        return Ok(result);
    }
}
