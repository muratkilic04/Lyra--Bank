using BankAPI.Data;
using BankAPI.DTOs;
using BankAPI.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BankAPI.Services;

public class UserService
{
    private readonly BankDbContext _db;

    public UserService(BankDbContext db)
    {
        _db = db;
    }

    // Get user profile (with masked sensitive data)
    public async Task<ApiResponse<UserProfileResponse>> GetProfile(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return ApiResponse<UserProfileResponse>.Fail("User not found.");

        return ApiResponse<UserProfileResponse>.Ok(new UserProfileResponse
        {
            Id = user.Id,
            TCKimlikNo = IbanGenerator.MaskTCKimlik(user.TCKimlikNo),
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phone = IbanGenerator.MaskPhone(user.Phone),
            Role = user.Role,
            CreatedAt = user.CreatedAt
        });
    }

    // Update limited profile fields
    public async Task<ApiResponse<UserProfileResponse>> UpdateProfile(int userId, UpdateProfileRequest request)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return ApiResponse<UserProfileResponse>.Fail("User not found.");

        if (!string.IsNullOrWhiteSpace(request.FirstName))
            user.FirstName = request.FirstName;

        if (!string.IsNullOrWhiteSpace(request.LastName))
            user.LastName = request.LastName;

        if (!string.IsNullOrWhiteSpace(request.Email))
            user.Email = request.Email;

        await _db.SaveChangesAsync();

        return ApiResponse<UserProfileResponse>.Ok(new UserProfileResponse
        {
            Id = user.Id,
            TCKimlikNo = IbanGenerator.MaskTCKimlik(user.TCKimlikNo),
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phone = IbanGenerator.MaskPhone(user.Phone),
            Role = user.Role,
            CreatedAt = user.CreatedAt
        }, "Profile updated successfully.");
    }
}
