using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankAPI.Entities;

public class Loan
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required, StringLength(30)]
    public string LoanType { get; set; } = string.Empty; // Personal, Home, Car, Education

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal InterestRate { get; set; }

    public int TermMonths { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MonthlyPayment { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPayment { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal RemainingAmount { get; set; }

    public int PaidInstallments { get; set; } = 0;

    [Required, StringLength(20)]
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Active, Completed

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<LoanPayment> LoanPayments { get; set; } = new List<LoanPayment>();
}
