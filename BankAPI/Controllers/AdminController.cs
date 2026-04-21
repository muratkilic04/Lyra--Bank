using BankAPI.DTOs;
using BankAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AdminService _adminService;

    public AdminController(AdminService adminService)
    {
        _adminService = adminService;
    }

    // GET api/admin/users
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var result = await _adminService.GetAllUsers();
        return Ok(result);
    }

    // GET api/admin/accounts
    [HttpGet("accounts")]
    public async Task<IActionResult> GetAllAccounts()
    {
        var result = await _adminService.GetAllAccounts();
        return Ok(result);
    }

    // GET api/admin/loans
    [HttpGet("loans")]
    public async Task<IActionResult> GetAllLoans()
    {
        var result = await _adminService.GetAllLoans();
        return Ok(result);
    }

    // PUT api/admin/loans/{id}
    [HttpPut("loans/{id}")]
    public async Task<IActionResult> ProcessLoan(int id, [FromBody] LoanApprovalRequest request)
    {
        var result = await _adminService.ProcessLoanApplication(id, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
