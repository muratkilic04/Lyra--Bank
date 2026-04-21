using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankAPI.Entities;

public class Account
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required, StringLength(20)]
    public string AccountNumber { get; set; } = string.Empty;

    [Required, StringLength(34)]
    public string IBAN { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Balance { get; set; } = 0;

    [Required, StringLength(3)]
    public string Currency { get; set; } = "TRY";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Card> Cards { get; set; } = new List<Card>();
}
