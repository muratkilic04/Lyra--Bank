using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BankAPI.Data;
using BankAPI.DTOs;
using BankAPI.Entities;
using BankAPI.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BankAPI.Services;

public class AuthService
{
    private readonly BankDbContext _db;
    private readonly IConfiguration _config;
    private readonly IEmailService _emailService;

    public AuthService(BankDbContext db, IConfiguration config, IEmailService emailService)
    {
        _db = db;
        _config = config;
        _emailService = emailService;
    }

    // Step 1: Send verification code via email (phone is used as the record key only)
    public async Task<ApiResponse> SendVerificationCode(string phone, string purpose = "Registration", string? email = null)
    {
        // Generate a 6-digit code
        var code = new Random().Next(100000, 999999).ToString();

        var verification = new VerificationCode
        {
            Phone = phone,
            Code = code,
            Purpose = purpose,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5)
        };

        _db.VerificationCodes.Add(verification);
        await _db.SaveChangesAsync();

        if (!string.IsNullOrEmpty(email) && _emailService.IsConfigured)
        {
            var emailBody = $@"
                <div style='font-family:Arial;padding:20px;'>
                    <h2 style='color:#1a237e;'>LyraBank</h2>
                    <p>Dogrulama kodunuz:</p>
                    <h1 style='color:#0d47a1;letter-spacing:8px;'>{code}</h1>
                    <p>Bu kod 5 dakika icinde gecerlidir.</p>
                </div>";
            var sent = await _emailService.SendEmailAsync(email, "LyraBank - Dogrulama Kodu", emailBody);
            if (sent)
                return ApiResponse.Ok("Dogrulama kodu e-posta adresinize gonderildi.");
        }

        // Demo mode fallback (e-posta yapilandirilmamissa kodu response'ta donduruyoruz)
        return ApiResponse.Ok($"Dogrulama kodu gonderildi. (Demo kod: {code})");
    }

    // Step 2: Verify phone code
    public async Task<ApiResponse> VerifyPhone(VerifyPhoneRequest request)
    {
        var verification = await _db.VerificationCodes
            .Where(v => v.Phone == request.Phone
                     && v.Code == request.Code
                     && !v.IsUsed
                     && v.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(v => v.CreatedAt)
            .FirstOrDefaultAsync();

        if (verification == null)
            return ApiResponse.Fail("Invalid or expired verification code.");

        verification.IsUsed = true;
        await _db.SaveChangesAsync();

        return ApiResponse.Ok("Phone verified successfully.");
    }

    // Step 3: Register user
    public async Task<ApiResponse<LoginResponse>> Register(RegisterRequest request)
    {
        // Validate TC Kimlik No (must be 11 digits)
        if (string.IsNullOrEmpty(request.TCKimlikNo) || request.TCKimlikNo.Length != 11
            || !request.TCKimlikNo.All(char.IsDigit))
            return ApiResponse<LoginResponse>.Fail("TC Kimlik No must be exactly 11 digits.");

        // Check if TC already exists
        if (await _db.Users.AnyAsync(u => u.TCKimlikNo == request.TCKimlikNo))
            return ApiResponse<LoginResponse>.Fail("This TC Kimlik No is already registered.");

        // Check if phone already exists
        if (await _db.Users.AnyAsync(u => u.Phone == request.Phone))
            return ApiResponse<LoginResponse>.Fail("This phone number is already registered.");

        // Check phone was verified
        var verified = await _db.VerificationCodes
            .AnyAsync(v => v.Phone == request.Phone && v.IsUsed && v.Purpose == "Registration");
        if (!verified)
            return ApiResponse<LoginResponse>.Fail("Phone number has not been verified.");

        // Create user + default account + debit card together so a mid-way failure
        // doesn't leave an orphan user record.
        var user = new User
        {
            TCKimlikNo = request.TCKimlikNo,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            IsPhoneVerified = true,
            Role = "User"
        };

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var account = new Account
            {
                UserId = user.Id,
                AccountNumber = IbanGenerator.GenerateAccountNumber(),
                IBAN = IbanGenerator.GenerateIBAN(),
                Balance = 0,
                Currency = "TRY"
            };
            _db.Accounts.Add(account);
            await _db.SaveChangesAsync();

            var card = new Card
            {
                AccountId = account.Id,
                CardNumber = IbanGenerator.GenerateCardNumber(),
                CardHolderName = $"{user.FirstName} {user.LastName}".ToUpperInvariant(),
                ExpiryDate = DateTime.UtcNow.AddYears(4),
                CVV = IbanGenerator.GenerateCVV(),
                CardType = "Debit",
                IsActive = true
            };
            _db.Cards.Add(card);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }

        // Generate JWT token
        var token = GenerateJwtToken(user);

        return ApiResponse<LoginResponse>.Ok(new LoginResponse
        {
            Token = token,
            FullName = $"{user.FirstName} {user.LastName}",
            Role = user.Role
        }, "Registration successful.");
    }

    // Login
    public async Task<ApiResponse<LoginResponse>> Login(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.TCKimlikNo == request.TCKimlikNo);
        if (user == null)
            return ApiResponse<LoginResponse>.Fail("Invalid TC Kimlik No or password.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return ApiResponse<LoginResponse>.Fail("Invalid TC Kimlik No or password.");

        var token = GenerateJwtToken(user);

        return ApiResponse<LoginResponse>.Ok(new LoginResponse
        {
            Token = token,
            FullName = $"{user.FirstName} {user.LastName}",
            Role = user.Role
        }, "Login successful.");
    }

    // Forgot password: send reset code to the user's registered email
    public async Task<ApiResponse> ForgotPassword(ForgotPasswordRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(
            u => u.TCKimlikNo == request.TCKimlikNo && u.Phone == request.Phone);

        if (user == null)
            return ApiResponse.Fail("No account found with this TC Kimlik No and phone number.");

        return await SendVerificationCode(request.Phone, "PasswordReset", user.Email);
    }

    // Reset password with code
    public async Task<ApiResponse> ResetPassword(ResetPasswordRequest request)
    {
        var verification = await _db.VerificationCodes
            .Where(v => v.Phone == request.Phone
                     && v.Code == request.Code
                     && !v.IsUsed
                     && v.Purpose == "PasswordReset"
                     && v.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(v => v.CreatedAt)
            .FirstOrDefaultAsync();

        if (verification == null)
            return ApiResponse.Fail("Invalid or expired verification code.");

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Phone == request.Phone);
        if (user == null)
            return ApiResponse.Fail("User not found.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        verification.IsUsed = true;
        await _db.SaveChangesAsync();

        return ApiResponse.Ok("Password reset successfully.");
    }

    // Generate JWT token
    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("TCKimlikNo", user.TCKimlikNo)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
