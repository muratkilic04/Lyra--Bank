namespace BankAPI.DTOs;

public class UserProfileResponse
{
    public int Id { get; set; }
    public string TCKimlikNo { get; set; } = string.Empty; // Masked: ***********34
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty; // Masked: *******8901
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UpdateProfileRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
}
