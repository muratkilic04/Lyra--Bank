using BankAPI.DTOs;
using BankAPI.Entities;
using BankAPI.Services;

namespace BankAPI.Tests;

public class TransferServiceTests
{
    private const int UserId = 1;
    private const int OtherUserId = 2;

    private static async Task<(TransferService svc, BankAPI.Data.BankDbContext db,
                               Account from, Account to)> SetupAsync()
    {
        var db = TestHelpers.CreateDb();

        var from = new Account
        {
            Id = 1, UserId = UserId,
            AccountNumber = "1001", IBAN = "TR0000000000000000000001",
            Balance = 1000m, Currency = "TRY", IsActive = true
        };
        var to = new Account
        {
            Id = 2, UserId = OtherUserId,
            AccountNumber = "1002", IBAN = "TR0000000000000000000002",
            Balance = 500m, Currency = "TRY", IsActive = true
        };

        db.Accounts.AddRange(from, to);
        await db.SaveChangesAsync();

        return (new TransferService(db), db, from, to);
    }

    [Fact]
    public async Task Transfer_WithZeroAmount_Fails()
    {
        var (svc, _, from, to) = await SetupAsync();
        var result = await svc.Transfer(UserId, new TransferRequest
        {
            FromAccountId = from.Id, ToIBAN = to.IBAN, Amount = 0
        });

        Assert.False(result.Success);
        Assert.Contains("greater than zero", result.Message);
    }

    [Fact]
    public async Task Transfer_WithInsufficientBalance_Fails()
    {
        var (svc, db, from, to) = await SetupAsync();
        var result = await svc.Transfer(UserId, new TransferRequest
        {
            FromAccountId = from.Id, ToIBAN = to.IBAN, Amount = 5000m
        });

        Assert.False(result.Success);
        Assert.Contains("Insufficient", result.Message);

        // No partial state change
        Assert.Equal(1000m, (await db.Accounts.FindAsync(from.Id))!.Balance);
        Assert.Equal(500m, (await db.Accounts.FindAsync(to.Id))!.Balance);
    }

    [Fact]
    public async Task Transfer_ToUnknownIBAN_Fails()
    {
        var (svc, _, from, _) = await SetupAsync();
        var result = await svc.Transfer(UserId, new TransferRequest
        {
            FromAccountId = from.Id, ToIBAN = "TR9999999999999999999999", Amount = 10m
        });

        Assert.False(result.Success);
        Assert.Contains("IBAN not found", result.Message);
    }

    [Fact]
    public async Task Transfer_ToSameAccount_Fails()
    {
        var (svc, _, from, _) = await SetupAsync();
        var result = await svc.Transfer(UserId, new TransferRequest
        {
            FromAccountId = from.Id, ToIBAN = from.IBAN, Amount = 10m
        });

        Assert.False(result.Success);
        Assert.Contains("same account", result.Message);
    }

    [Fact]
    public async Task Transfer_FromOtherUsersAccount_Fails()
    {
        var (svc, _, _, to) = await SetupAsync();
        var result = await svc.Transfer(UserId, new TransferRequest
        {
            FromAccountId = to.Id, // belongs to OtherUserId
            ToIBAN = "TR0000000000000000000001",
            Amount = 10m
        });

        Assert.False(result.Success);
        Assert.Contains("Source account not found", result.Message);
    }

    [Fact]
    public async Task Transfer_Successful_UpdatesBalancesAndCreatesTwoTransactions()
    {
        var (svc, db, from, to) = await SetupAsync();
        var result = await svc.Transfer(UserId, new TransferRequest
        {
            FromAccountId = from.Id, ToIBAN = to.IBAN, Amount = 250m,
            Description = "Test transfer"
        });

        Assert.True(result.Success);

        Assert.Equal(750m, (await db.Accounts.FindAsync(from.Id))!.Balance);
        Assert.Equal(750m, (await db.Accounts.FindAsync(to.Id))!.Balance);

        var txs = db.Transactions.ToList();
        Assert.Equal(2, txs.Count);
        Assert.Contains(txs, t => t.Type == "TransferOut" && t.AccountId == from.Id);
        Assert.Contains(txs, t => t.Type == "TransferIn" && t.AccountId == to.Id);
    }
}
