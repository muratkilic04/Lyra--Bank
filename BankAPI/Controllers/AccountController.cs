using BankAPI.DTOs;
using BankAPI.Helpers;
using BankAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly AccountService _accountService;

    public AccountController(AccountService accountService)
    {
        _accountService = accountService;
    }

    // GET api/account
    [HttpGet]
    public async Task<IActionResult> GetAccounts()
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _accountService.GetUserAccounts(userId);
        return Ok(result);
    }

    // GET api/account/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAccount(int id)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _accountService.GetAccountById(id, userId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // POST api/account
    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequest request)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _accountService.CreateAccount(userId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // POST api/account/deposit
    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositWithdrawRequest request)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _accountService.Deposit(userId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // POST api/account/withdraw
    [HttpPost("withdraw")]
    public async Task<IActionResult> Withdraw([FromBody] DepositWithdrawRequest request)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _accountService.Withdraw(userId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
