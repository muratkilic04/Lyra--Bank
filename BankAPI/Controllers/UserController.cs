using BankAPI.DTOs;
using BankAPI.Helpers;
using BankAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    // GET api/user/profile
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _userService.GetProfile(userId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // PUT api/user/profile
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = UserClaimsHelper.GetUserId(User);
        var result = await _userService.UpdateProfile(userId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
