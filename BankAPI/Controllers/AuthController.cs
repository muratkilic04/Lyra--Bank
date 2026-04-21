using BankAPI.DTOs;
using BankAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    // POST api/auth/send-code
    [HttpPost("send-code")]
    public async Task<IActionResult> SendVerificationCode([FromBody] SendCodeRequest request)
    {
        var result = await _authService.SendVerificationCode(request.Phone, request.Purpose ?? "Registration", request.Email);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // POST api/auth/verify-phone
    [HttpPost("verify-phone")]
    public async Task<IActionResult> VerifyPhone([FromBody] VerifyPhoneRequest request)
    {
        var result = await _authService.VerifyPhone(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // POST api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.Register(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // POST api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.Login(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // POST api/auth/forgot-password
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var result = await _authService.ForgotPassword(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // POST api/auth/reset-password
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await _authService.ResetPassword(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

// Simple DTO for send-code endpoint
public class SendCodeRequest
{
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Purpose { get; set; }
}
