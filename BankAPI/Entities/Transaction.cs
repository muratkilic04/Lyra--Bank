using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankAPI.Entities;

public class Transaction
{
    public int Id { get; set; }

    public int AccountId { get; set; }

    [Required, StringLength(30)]
    public string Type { get; set; } = string.Empty; // Deposit, Withdrawal, TransferOut, TransferIn, LoanPayment, LoanDisbursement

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [StringLength(200)]
    public string Description { get; set; } = string.Empty;

    // For transfers: the other account's ID
    public int? RelatedAccountId { get; set; }

    [StringLength(34)]
    public string? RelatedIBAN { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Account Account { get; set; } = null!;
}
