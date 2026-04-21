using System.ComponentModel.DataAnnotations;

namespace BankAPI.Entities;

public class VerificationCode
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    [Required, StringLength(15)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(6)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Purpose { get; set; } = "Registration"; // Registration, PasswordReset

    public DateTime ExpiresAt { get; set; }

    public bool IsUsed { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User? User { get; set; }
}
