using System.ComponentModel.DataAnnotations;

namespace BankAPI.DTOs;

public class TransferRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "FromAccountId is required.")]
    public int FromAccountId { get; set; }

    [Required, StringLength(34, MinimumLength = 10, ErrorMessage = "Recipient IBAN is invalid.")]
    public string ToIBAN { get; set; } = string.Empty;

    [Range(0.01, 1_000_000_000, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
}

public class TransactionResponse
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? RelatedIBAN { get; set; }
    public DateTime CreatedAt { get; set; }
}
