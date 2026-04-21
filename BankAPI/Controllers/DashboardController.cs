using BankAPI.Helpers;
using BankAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _dashboardService;

    public DashboardController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // GET api/dashboard
    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _dashboardService.GetDashboardSummary(userId);
        return Ok(result);
    }
}
