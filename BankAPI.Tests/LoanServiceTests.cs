using BankAPI.DTOs;
using BankAPI.Entities;
using BankAPI.Services;

namespace BankAPI.Tests;

public class LoanServiceTests
{
    private const int UserId = 1;

    private static async Task<(LoanService svc, BankAPI.Data.BankDbContext db, Account acc)>
        SetupAsync(decimal balance = 10_000m)
    {
        var db = TestHelpers.CreateDb();
        var acc = new Account
        {
            Id = 1, UserId = UserId,
            AccountNumber = "1001", IBAN = "TR0000000000000000000001",
            Balance = balance, Currency = "TRY", IsActive = true
        };
        db.Accounts.Add(acc);
        await db.SaveChangesAsync();

        return (new LoanService(db), db, acc);
    }

    [Fact]
    public async Task GetLoanOptions_ReturnsAllLoanTypes()
    {
        var (svc, _, _) = await SetupAsync();
        var result = svc.GetLoanOptions();

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Contains(result.Data!, o => o.LoanType == "Personal");
        Assert.Contains(result.Data!, o => o.LoanType == "Home");
    }

    [Fact]
    public async Task ApplyForLoan_InvalidType_Fails()
    {
        var (svc, _, acc) = await SetupAsync();
        var result = await svc.ApplyForLoan(UserId, new LoanApplicationRequest
        {
            LoanType = "UnknownType",
            Amount = 5000, TermMonths = 12, AccountId = acc.Id
        });

        Assert.False(result.Success);
        Assert.Contains("Invalid loan type", result.Message);
    }

    [Fact]
    public async Task ApplyForLoan_AmountBelowMin_Fails()
    {
        var (svc, _, acc) = await SetupAsync();
        var result = await svc.ApplyForLoan(UserId, new LoanApplicationRequest
        {
            LoanType = "Personal",
            Amount = 10, // below MinAmount = 1000
            TermMonths = 12,
            AccountId = acc.Id
        });

        Assert.False(result.Success);
        Assert.Contains("Amount must be between", result.Message);
    }

    [Fact]
    public async Task ApplyForLoan_Valid_CreatesPendingLoan()
    {
        var (svc, db, acc) = await SetupAsync();
        var result = await svc.ApplyForLoan(UserId, new LoanApplicationRequest
        {
            LoanType = "Personal",
            Amount = 5000, TermMonths = 12, AccountId = acc.Id
        });

        Assert.True(result.Success);
        Assert.Equal("Pending", result.Data!.Status);
        Assert.Single(db.Loans);
    }

    [Fact]
    public async Task MakePayment_InsufficientBalance_Fails()
    {
        var (svc, db, acc) = await SetupAsync(balance: 10m);
        db.Loans.Add(new Loan
        {
            Id = 1, UserId = UserId, LoanType = "Personal",
            Amount = 5000, InterestRate = 2.99m, TermMonths = 12,
            MonthlyPayment = 440m, TotalPayment = 5280m, RemainingAmount = 5280m,
            Status = "Active"
        });
        await db.SaveChangesAsync();

        var result = await svc.MakePayment(UserId, new LoanPaymentRequest
        {
            LoanId = 1, AccountId = acc.Id
        });

        Assert.False(result.Success);
        Assert.Contains("Insufficient balance", result.Message);
        Assert.Equal(10m, (await db.Accounts.FindAsync(acc.Id))!.Balance);
    }

    [Fact]
    public async Task MakePayment_Successful_DecrementsBalanceAndLoan()
    {
        var (svc, db, acc) = await SetupAsync(balance: 2000m);
        db.Loans.Add(new Loan
        {
            Id = 1, UserId = UserId, LoanType = "Personal",
            Amount = 5000, InterestRate = 2.99m, TermMonths = 12,
            MonthlyPayment = 440m, TotalPayment = 5280m, RemainingAmount = 5280m,
            Status = "Active"
        });
        await db.SaveChangesAsync();

        var result = await svc.MakePayment(UserId, new LoanPaymentRequest
        {
            LoanId = 1, AccountId = acc.Id
        });

        Assert.True(result.Success);
        Assert.Equal(1560m, (await db.Accounts.FindAsync(acc.Id))!.Balance);

        var loan = await db.Loans.FindAsync(1);
        Assert.Equal(4840m, loan!.RemainingAmount);
        Assert.Equal(1, loan.PaidInstallments);
        Assert.Single(db.LoanPayments);
        Assert.Contains(db.Transactions, t => t.Type == "LoanPayment");
    }
}
