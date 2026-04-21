using BankAPI.DTOs;
using BankAPI.Helpers;
using BankAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoanController : ControllerBase
{
    private readonly LoanService _loanService;

    public LoanController(LoanService loanService)
    {
        _loanService = loanService;
    }

    // GET api/loan/options
    [HttpGet("options")]
    public IActionResult GetLoanOptions()
    {
        var result = _loanService.GetLoanOptions();
        return Ok(result);
    }

    // POST api/loan/apply
    [HttpPost("apply")]
    public async Task<IActionResult> ApplyForLoan([FromBody] LoanApplicationRequest request)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _loanService.ApplyForLoan(userId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // GET api/loan
    [HttpGet]
    public async Task<IActionResult> GetLoans()
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _loanService.GetUserLoans(userId);
        return Ok(result);
    }

    // POST api/loan/pay
    [HttpPost("pay")]
    public async Task<IActionResult> MakePayment([FromBody] LoanPaymentRequest request)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _loanService.MakePayment(userId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // GET api/loan/{loanId}/payments
    [HttpGet("{loanId}/payments")]
    public async Task<IActionResult> GetLoanPayments(int loanId)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _loanService.GetLoanPayments(userId, loanId);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
