using BankAPI.Data;
using BankAPI.DTOs;
using BankAPI.Entities;
using BankAPI.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BankAPI.Services;

public class TransferService
{
    private readonly BankDbContext _db;

    public TransferService(BankDbContext db)
    {
        _db = db;
    }

    // Transfer money via IBAN
    public async Task<ApiResponse> Transfer(int userId, TransferRequest request)
    {
        if (request.Amount <= 0)
            return ApiResponse.Fail("Amount must be greater than zero.");

        // Validate sender account belongs to user
        var fromAccount = await _db.Accounts
            .FirstOrDefaultAsync(a => a.Id == request.FromAccountId && a.UserId == userId);

        if (fromAccount == null)
            return ApiResponse.Fail("Source account not found.");

        if (fromAccount.Balance < request.Amount)
            return ApiResponse.Fail("Insufficient balance.");

        // Find recipient account by IBAN
        var toAccount = await _db.Accounts
            .FirstOrDefaultAsync(a => a.IBAN == request.ToIBAN && a.IsActive);

        if (toAccount == null)
            return ApiResponse.Fail("Recipient IBAN not found.");

        if (fromAccount.Id == toAccount.Id)
            return ApiResponse.Fail("Cannot transfer to the same account.");

        var description = string.IsNullOrEmpty(request.Description) ? "Money transfer" : request.Description;

        // Wrap the whole money movement in a DB transaction so balance updates
        // and transaction records commit together (or roll back on any failure).
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            fromAccount.Balance -= request.Amount;
            toAccount.Balance += request.Amount;

            _db.Transactions.Add(new Transaction
            {
                AccountId = fromAccount.Id,
                Type = "TransferOut",
                Amount = request.Amount,
                Description = description,
                RelatedAccountId = toAccount.Id,
                RelatedIBAN = toAccount.IBAN
            });

            _db.Transactions.Add(new Transaction
            {
                AccountId = toAccount.Id,
                Type = "TransferIn",
                Amount = request.Amount,
                Description = $"Transfer from {fromAccount.IBAN}",
                RelatedAccountId = fromAccount.Id,
                RelatedIBAN = fromAccount.IBAN
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }

        return ApiResponse.Ok("Transfer completed successfully.");
    }

    // Get transaction history for an account
    public async Task<ApiResponse<List<TransactionResponse>>> GetTransactions(int userId, int accountId)
    {
        // Verify account belongs to user
        var accountExists = await _db.Accounts
            .AnyAsync(a => a.Id == accountId && a.UserId == userId);

        if (!accountExists)
            return ApiResponse<List<TransactionResponse>>.Fail("Account not found.");

        var transactions = await _db.Transactions
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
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

        return ApiResponse<List<TransactionResponse>>.Ok(transactions);
    }

    // Get all transactions across all user accounts (for dashboard)
    public async Task<ApiResponse<List<TransactionResponse>>> GetAllUserTransactions(int userId, int count = 10)
    {
        var userAccountIds = await _db.Accounts
            .Where(a => a.UserId == userId)
            .Select(a => a.Id)
            .ToListAsync();

        var transactions = await _db.Transactions
            .Where(t => userAccountIds.Contains(t.AccountId))
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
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

        return ApiResponse<List<TransactionResponse>>.Ok(transactions);
    }
}
