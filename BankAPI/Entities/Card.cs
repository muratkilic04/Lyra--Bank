using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankAPI.Entities;

public class Card
{
    public int Id { get; set; }

    public int AccountId { get; set; }

    [Required, StringLength(19)]
    public string CardNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string CardHolderName { get; set; } = string.Empty;

    public DateTime ExpiryDate { get; set; }

    [Required, StringLength(4)]
    public string CVV { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string CardType { get; set; } = "Debit"; // Debit, Credit

    public bool IsActive { get; set; } = true;

    // Credit card specific fields
    [Column(TypeName = "decimal(18,2)")]
    public decimal? CreditLimit { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? CurrentDebt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Account Account { get; set; } = null!;
}
