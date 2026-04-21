using BankAPI.Data;
using BankAPI.DTOs;
using BankAPI.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BankAPI.Services;

public class CardService
{
    private readonly BankDbContext _db;

    public CardService(BankDbContext db)
    {
        _db = db;
    }

    // Get all cards for a user
    public async Task<ApiResponse<List<CardResponse>>> GetUserCards(int userId)
    {
        var userAccountIds = await _db.Accounts
            .Where(a => a.UserId == userId)
            .Select(a => a.Id)
            .ToListAsync();

        var cards = await _db.Cards
            .Where(c => userAccountIds.Contains(c.AccountId))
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

        return ApiResponse<List<CardResponse>>.Ok(cards);
    }
}
