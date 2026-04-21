using BankAPI.Data;
using BankAPI.DTOs;
using BankAPI.Entities;
using BankAPI.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BankAPI.Services;

public class AccountService
{
    private readonly BankDbContext _db;

    public AccountService(BankDbContext db)
    {
        _db = db;
    }

    // Get all accounts for a user
    public async Task<ApiResponse<List<AccountResponse>>> GetUserAccounts(int userId)
    {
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

        return ApiResponse<List<AccountResponse>>.Ok(accounts);
    }

    // Get single account details
    public async Task<ApiResponse<AccountResponse>> GetAccountById(int accountId, int userId)
    {
        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.Id == accountId && a.UserId == userId);

        if (account == null)
            return ApiResponse<AccountResponse>.Fail("Account not found.");

        return ApiResponse<AccountResponse>.Ok(new AccountResponse
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            IBAN = account.IBAN,
            Balance = account.Balance,
            Currency = account.Currency,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt
        });
    }

    // Create a new account
    public async Task<ApiResponse<AccountResponse>> CreateAccount(int userId, CreateAccountRequest request)
    {
        var account = new Account
        {
            UserId = userId,
            AccountNumber = IbanGenerator.GenerateAccountNumber(),
            IBAN = IbanGenerator.GenerateIBAN(),
            Balance = 0,
            Currency = request.Currency
        };

        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();

        // Create a debit card for the new account
        var user = await _db.Users.FindAsync(userId);
        var card = new Card
        {
            AccountId = account.Id,
            CardNumber = IbanGenerator.GenerateCardNumber(),
            CardHolderName = $"{user!.FirstName} {user.LastName}".ToUpperInvariant(),
            ExpiryDate = DateTime.UtcNow.AddYears(4),
            CVV = IbanGenerator.GenerateCVV(),
            CardType = "Debit",
            IsActive = true
        };
        _db.Cards.Add(card);
        await _db.SaveChangesAsync();

        return ApiResponse<AccountResponse>.Ok(new AccountResponse
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            IBAN = account.IBAN,
            Balance = account.Balance,
            Currency = account.Currency,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt
        }, "Account created successfully.");
    }

    // Deposit money
    public async Task<ApiResponse<AccountResponse>> Deposit(int userId, DepositWithdrawRequest request)
    {
        if (request.Amount <= 0)
            return ApiResponse<AccountResponse>.Fail("Amount must be greater than zero.");

        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.UserId == userId);

        if (account == null)
            return ApiResponse<AccountResponse>.Fail("Account not found.");

        account.Balance += request.Amount;

        var transaction = new Transaction
        {
            AccountId = account.Id,
            Type = "Deposit",
            Amount = request.Amount,
            Description = string.IsNullOrEmpty(request.Description) ? "Cash deposit" : request.Description
        };
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        return ApiResponse<AccountResponse>.Ok(new AccountResponse
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            IBAN = account.IBAN,
            Balance = account.Balance,
            Currency = account.Currency,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt
        }, "Deposit successful.");
    }

    // Withdraw money
    public async Task<ApiResponse<AccountResponse>> Withdraw(int userId, DepositWithdrawRequest request)
    {
        if (request.Amount <= 0)
            return ApiResponse<AccountResponse>.Fail("Amount must be greater than zero.");

        var account = await _db.Accounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.UserId == userId);

        if (account == null)
            return ApiResponse<AccountResponse>.Fail("Account not found.");

        if (account.Balance < request.Amount)
            return ApiResponse<AccountResponse>.Fail("Insufficient balance.");

        account.Balance -= request.Amount;

        var transaction = new Transaction
        {
            AccountId = account.Id,
            Type = "Withdrawal",
            Amount = request.Amount,
            Description = string.IsNullOrEmpty(request.Description) ? "Cash withdrawal" : request.Description
        };
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        return ApiResponse<AccountResponse>.Ok(new AccountResponse
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            IBAN = account.IBAN,
            Balance = account.Balance,
            Currency = account.Currency,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt
        }, "Withdrawal successful.");
    }
}
