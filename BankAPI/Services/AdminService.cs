using BankAPI.Data;
using BankAPI.DTOs;
using BankAPI.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BankAPI.Services;

public class AdminService
{
    private readonly BankDbContext _db;

    public AdminService(BankDbContext db)
    {
        _db = db;
    }

    // Get all users
    public async Task<ApiResponse<List<AdminUserResponse>>> GetAllUsers()
    {
        var users = await _db.Users
            .Include(u => u.Accounts)
            .Select(u => new AdminUserResponse
            {
                Id = u.Id,
                TCKimlikNo = u.TCKimlikNo,
                FullName = $"{u.FirstName} {u.LastName}",
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role,
                AccountCount = u.Accounts.Count,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<List<AdminUserResponse>>.Ok(users);
    }

    // Get all accounts
    public async Task<ApiResponse<List<AdminAccountResponse>>> GetAllAccounts()
    {
        var accounts = await _db.Accounts
            .Include(a => a.User)
            .Select(a => new AdminAccountResponse
            {
                Id = a.Id,
                OwnerName = $"{a.User.FirstName} {a.User.LastName}",
                AccountNumber = a.AccountNumber,
                IBAN = a.IBAN,
                Balance = a.Balance,
                Currency = a.Currency,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<List<AdminAccountResponse>>.Ok(accounts);
    }

    // Get all loan applications
    public async Task<ApiResponse<List<LoanResponse>>> GetAllLoans()
    {
        var loans = await _db.Loans
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new LoanResponse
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
            })
            .ToListAsync();

        return ApiResponse<List<LoanResponse>>.Ok(loans);
    }

    // Approve or reject a loan
    public async Task<ApiResponse> ProcessLoanApplication(int loanId, LoanApprovalRequest request)
    {
        var loan = await _db.Loans.FindAsync(loanId);
        if (loan == null)
            return ApiResponse.Fail("Loan not found.");

        if (loan.Status != "Pending")
            return ApiResponse.Fail("Loan has already been processed.");

        if (request.Approve)
        {
            loan.Status = "Active";
            loan.ApprovedAt = DateTime.UtcNow;

            // Disburse loan amount to user's first account
            var account = await _db.Accounts
                .FirstOrDefaultAsync(a => a.UserId == loan.UserId && a.IsActive);

            if (account != null)
            {
                account.Balance += loan.Amount;

                _db.Transactions.Add(new Entities.Transaction
                {
                    AccountId = account.Id,
                    Type = "LoanDisbursement",
                    Amount = loan.Amount,
                    Description = $"{loan.LoanType} loan disbursement"
                });
            }
        }
        else
        {
            loan.Status = "Rejected";
        }

        await _db.SaveChangesAsync();

        return ApiResponse.Ok(request.Approve ? "Loan approved and disbursed." : "Loan rejected.");
    }
}
