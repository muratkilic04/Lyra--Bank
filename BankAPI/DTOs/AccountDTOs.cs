using System.ComponentModel.DataAnnotations;

namespace BankAPI.DTOs;

public class AccountResponse
{
    public int Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string IBAN { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAccountRequest
{
    [Required, StringLength(5, MinimumLength = 3)]
    public string Currency { get; set; } = "TRY";
}

public class DepositWithdrawRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "AccountId is required.")]
    public int AccountId { get; set; }

    [Range(0.01, 1_000_000_000, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
}
