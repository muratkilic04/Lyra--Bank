using System.ComponentModel.DataAnnotations.Schema;

namespace BankAPI.Entities;

public class LoanPayment
{
    public int Id { get; set; }

    public int LoanId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public int InstallmentNumber { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    // Navigation
    public Loan Loan { get; set; } = null!;
}
