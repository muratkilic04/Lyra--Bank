using System.ComponentModel.DataAnnotations;

namespace BankAPI.DTOs;

public class LoanOptionResponse
{
    public string LoanType { get; set; } = string.Empty;
    public decimal InterestRate { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
}

public class LoanApplicationRequest
{
    [Required, StringLength(30)]
    public string LoanType { get; set; } = string.Empty;

    [Range(0.01, 1_000_000_000, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [Range(1, 360, ErrorMessage = "Term must be between 1 and 360 months.")]
    public int TermMonths { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "AccountId is required.")]
    public int AccountId { get; set; } // Account to receive the loan money
}

public class LoanResponse
{
    public int Id { get; set; }
    public string LoanType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal TotalPayment { get; set; }
    public decimal RemainingAmount { get; set; }
    public int PaidInstallments { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
}

public class LoanPaymentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "LoanId is required.")]
    public int LoanId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "AccountId is required.")]
    public int AccountId { get; set; } // Account to pay from
}

public class LoanPaymentResponse
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
    public int InstallmentNumber { get; set; }
    public DateTime PaymentDate { get; set; }
}
