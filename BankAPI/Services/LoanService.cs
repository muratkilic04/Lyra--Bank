using BankAPI.Data;
using BankAPI.DTOs;
using BankAPI.Entities;
using BankAPI.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BankAPI.Services;

public class LoanService
{
    private readonly BankDbContext _db;

    // Available loan options with interest rates and limits
    private static readonly List<LoanOptionResponse> _loanOptions = new()
    {
        new() { LoanType = "Personal", InterestRate = 2.99m, MinTermMonths = 3, MaxTermMonths = 36, MinAmount = 1000, MaxAmount = 100000 },
        new() { LoanType = "Home", InterestRate = 1.49m, MinTermMonths = 12, MaxTermMonths = 120, MinAmount = 50000, MaxAmount = 2000000 },
        new() { LoanType = "Car", InterestRate = 1.99m, MinTermMonths = 6, MaxTermMonths = 60, MinAmount = 10000, MaxAmount = 500000 },
        new() { LoanType = "Education", InterestRate = 0.99m, MinTermMonths = 6, MaxTermMonths = 48, MinAmount = 5000, MaxAmount = 200000 }
    };

    public LoanService(BankDbContext db)
    {
        _db = db;
    }

    // Get available loan options
    public ApiResponse<List<LoanOptionResponse>> GetLoanOptions()
    {
        return ApiResponse<List<LoanOptionResponse>>.Ok(_loanOptions);
    }

    // Apply for a loan
    public async Task<ApiResponse<LoanResponse>> ApplyForLoan(int userId, LoanApplicationRequest request)
    {
        var option = _loanOptions.FirstOrDefault(o => o.LoanType == request.LoanType);
        if (option == null)
            return ApiResponse<LoanResponse>.Fail("Invalid loan type.");

        if (request.Amount < option.MinAmount || request.Amount > option.MaxAmount)
            return ApiResponse<LoanResponse>.Fail($"Amount must be between {option.MinAmount:N0} and {option.MaxAmount:N0} TL.");

        if (request.TermMonths < option.MinTermMonths || request.TermMonths > option.MaxTermMonths)
            return ApiResponse<LoanResponse>.Fail($"Term must be between {option.MinTermMonths} and {option.MaxTermMonths} months.");

        // Verify account belongs to user
        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.UserId == userId);
        if (account == null)
            return ApiResponse<LoanResponse>.Fail("Account not found.");

        // Calculate loan details
        decimal monthlyRate = option.InterestRate / 100;
        decimal totalPayment = request.Amount * (1 + monthlyRate * request.TermMonths / 12);
        decimal monthlyPayment = Math.Round(totalPayment / request.TermMonths, 2);
        totalPayment = Math.Round(monthlyPayment * request.TermMonths, 2);

        var loan = new Loan
        {
            UserId = userId,
            LoanType = request.LoanType,
            Amount = request.Amount,
            InterestRate = option.InterestRate,
            TermMonths = request.TermMonths,
            MonthlyPayment = monthlyPayment,
            TotalPayment = totalPayment,
            RemainingAmount = totalPayment,
            Status = "Pending"
        };

        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();

        return ApiResponse<LoanResponse>.Ok(MapToResponse(loan), "Loan application submitted successfully.");
    }

    // Get user's loans
    public async Task<ApiResponse<List<LoanResponse>>> GetUserLoans(int userId)
    {
        var loans = await _db.Loans
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => MapToResponse(l))
            .ToListAsync();

        return ApiResponse<List<LoanResponse>>.Ok(loans);
    }

    // Make a loan payment
    public async Task<ApiResponse<LoanPaymentResponse>> MakePayment(int userId, LoanPaymentRequest request)
    {
        var loan = await _db.Loans
            .Include(l => l.LoanPayments)
            .FirstOrDefaultAsync(l => l.Id == request.LoanId && l.UserId == userId);

        if (loan == null)
            return ApiResponse<LoanPaymentResponse>.Fail("Loan not found.");

        if (loan.Status != "Active")
            return ApiResponse<LoanPaymentResponse>.Fail("Loan is not active.");

        if (loan.RemainingAmount <= 0)
            return ApiResponse<LoanPaymentResponse>.Fail("Loan is already fully paid.");

        // Verify account and balance
        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.UserId == userId);

        if (account == null)
            return ApiResponse<LoanPaymentResponse>.Fail("Account not found.");

        var paymentAmount = Math.Min(loan.MonthlyPayment, loan.RemainingAmount);

        if (account.Balance < paymentAmount)
            return ApiResponse<LoanPaymentResponse>.Fail("Insufficient balance for loan payment.");

        // Wrap the loan payment in a DB transaction so balance, loan state and
        // transaction record commit together.
        using var tx = await _db.Database.BeginTransactionAsync();
        LoanPayment payment;
        try
        {
            account.Balance -= paymentAmount;
            loan.RemainingAmount -= paymentAmount;
            loan.PaidInstallments++;

            if (loan.RemainingAmount <= 0)
            {
                loan.RemainingAmount = 0;
                loan.Status = "Completed";
            }

            payment = new LoanPayment
            {
                LoanId = loan.Id,
                Amount = paymentAmount,
                InstallmentNumber = loan.PaidInstallments
            };
            _db.LoanPayments.Add(payment);

            _db.Transactions.Add(new Transaction
            {
                AccountId = account.Id,
                Type = "LoanPayment",
                Amount = paymentAmount,
                Description = $"{loan.LoanType} loan payment - Installment #{loan.PaidInstallments}"
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }

        return ApiResponse<LoanPaymentResponse>.Ok(new LoanPaymentResponse
        {
            Id = payment.Id,
            LoanId = loan.Id,
            Amount = paymentAmount,
            InstallmentNumber = payment.InstallmentNumber,
            PaymentDate = payment.PaymentDate
        }, "Payment successful.");
    }

    // Get loan payment history
    public async Task<ApiResponse<List<LoanPaymentResponse>>> GetLoanPayments(int userId, int loanId)
    {
        var loan = await _db.Loans.FirstOrDefaultAsync(l => l.Id == loanId && l.UserId == userId);
        if (loan == null)
            return ApiResponse<List<LoanPaymentResponse>>.Fail("Loan not found.");

        var payments = await _db.LoanPayments
            .Where(p => p.LoanId == loanId)
            .OrderByDescending(p => p.PaymentDate)
            .Select(p => new LoanPaymentResponse
            {
                Id = p.Id,
                LoanId = p.LoanId,
                Amount = p.Amount,
                InstallmentNumber = p.InstallmentNumber,
                PaymentDate = p.PaymentDate
            })
            .ToListAsync();

        return ApiResponse<List<LoanPaymentResponse>>.Ok(payments);
    }

    private static LoanResponse MapToResponse(Loan l) => new()
    {
        Id = l.Id,
        LoanType = l.LoanType,
        Amount = l.Amount,
        InterestRate = l.InterestRate,
        TermMonths = l.TermMonths,
        MonthlyPayment = l.MonthlyPayment,
        TotalPayment = l.TotalPayment,
        RemainingAmount = l.RemainingAmount,
        PaidInstallments = l.PaidInstallments,
        Status = l.Status,
        CreatedAt = l.CreatedAt,
        ApprovedAt = l.ApprovedAt
    };
}
