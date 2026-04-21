namespace BankAPI.DTOs;

public class CardResponse
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string CardNumber { get; set; } = string.Empty; // Masked: **** **** **** 1234
    public string CardHolderName { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty;
    public string CardType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public decimal? CreditLimit { get; set; }
    public decimal? CurrentDebt { get; set; }
}

public class ExchangeRateResponse
{
    public string FromCurrency { get; set; } = string.Empty;
    public string ToCurrency { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public DateTime LastUpdated { get; set; }
}
