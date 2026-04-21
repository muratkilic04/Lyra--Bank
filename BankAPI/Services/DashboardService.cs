using BankAPI.Data;
using BankAPI.DTOs;
using BankAPI.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BankAPI.Services;

public class DashboardService
{
    private readonly BankDbContext _db;
    private readonly ExchangeRateService _exchangeRateService;

    public DashboardService(BankDbContext db, ExchangeRateService exchangeRateService)
    {
        _db = db;
        _exchangeRateService = exchangeRateService;
    }

    public async Task<ApiResponse<DashboardSummaryResponse>> GetDashboardSummary(int userId)
    {
        // Get accounts
        var accounts = await _db.Accounts
            .Where(a => a.UserId == userId)
            .Select(a => new AccountResponse
            {
                Id = a.Id,
                AccountNumber = a.AccountNumber,
                IBAN = a.IBAN,
                Balance = a.Balance,
                Currency = a.Currency,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

        // Total balance
        var totalBalance = accounts.Sum(a => a.Balance);

        // Recent transactions (last 5)
        var accountIds = accounts.Select(a => a.Id).ToList();
        var recentTransactions = await _db.Transactions
            .Where(t => accountIds.Contains(t.AccountId))
            .OrderByDescending(t => t.CreatedAt)
            .Take(5)
            .Select(t => new TransactionResponse
            {
                Id = t.Id,
                AccountId = t.AccountId,
                Type = t.Type,
                Amount = t.Amount,
                Description = t.Description,
                RelatedIBAN = t.RelatedIBAN,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        // Active loans
        var activeLoans = await _db.Loans
            .Where(l => l.UserId == userId && (l.Status == "Active" || l.Status == "Pending"))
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

        // Cards
        var cards = await _db.Cards
            .Where(c => accountIds.Contains(c.AccountId))
            .Select(c => new CardResponse
            {
                Id = c.Id,
                AccountId = c.AccountId,
                CardNumber = IbanGenerator.MaskCardNumber(c.CardNumber),
                CardHolderName = c.CardHolderName,
                ExpiryDate = c.ExpiryDate.ToString("MM/yy"),
                CardType = c.CardType,
                IsActive = c.IsActive,
                CreditLimit = c.CreditLimit,
                CurrentDebt = c.CurrentDebt
            })
            .ToListAsync();

        // Exchange rates
        var ratesResult = await _exchangeRateService.GetExchangeRates();

        return ApiResponse<DashboardSummaryResponse>.Ok(new DashboardSummaryResponse
        {
            TotalBalance = totalBalance,
            Accounts = accounts,
            RecentTransactions = recentTransactions,
            ActiveLoans = activeLoans,
            Cards = cards,
            ExchangeRates = ratesResult.Data ?? new List<ExchangeRateResponse>()
        });
    }
}
