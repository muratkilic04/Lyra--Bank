using System.ComponentModel.DataAnnotations;

namespace BankAPI.DTOs;

// --- Registration ---
public class RegisterRequest
{
    [Required]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "TC Kimlik No must be exactly 11 digits.")]
    public string TCKimlikNo { get; set; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20, MinimumLength = 7)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    public string Password { get; set; } = string.Empty;
}

public class VerifyPhoneRequest
{
    [Required]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(6, MinimumLength = 4)]
    public string Code { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "TC Kimlik No must be exactly 11 digits.")]
    public string TCKimlikNo { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 1)]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class ForgotPasswordRequest
{
    [Required]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "TC Kimlik No must be exactly 11 digits.")]
    public string TCKimlikNo { get; set; } = string.Empty;

    [Required, StringLength(20, MinimumLength = 7)]
    public string Phone { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    [Required]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(6, MinimumLength = 4)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    public string NewPassword { get; set; } = string.Empty;
}
