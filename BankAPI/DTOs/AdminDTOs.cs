namespace BankAPI.DTOs;

public class AdminUserResponse
{
    public int Id { get; set; }
    public string TCKimlikNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int AccountCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminAccountResponse
{
    public int Id { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string IBAN { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LoanApprovalRequest
{
    public bool Approve { get; set; }
}

public class DashboardSummaryResponse
{
    public decimal TotalBalance { get; set; }
    public List<AccountResponse> Accounts { get; set; } = new();
    public List<TransactionResponse> RecentTransactions { get; set; } = new();
    public List<LoanResponse> ActiveLoans { get; set; } = new();
    public List<CardResponse> Cards { get; set; } = new();
    public List<ExchangeRateResponse> ExchangeRates { get; set; } = new();
}
