namespace BankAPI.Helpers;

// Generates realistic-looking Turkish IBAN numbers and account numbers
public static class IbanGenerator
{
    private static readonly Random _random = new();

    public static string GenerateAccountNumber()
    {
        // 16-digit account number
        return string.Concat(Enumerable.Range(0, 16).Select(_ => _random.Next(0, 10)));
    }

    public static string GenerateIBAN()
    {
        // Turkish IBAN format: TR + 2 check digits + 5 bank code + 1 reserve + 16 account number
        // We use a simplified version with bank code "00061" (simulated)
        string bankCode = "00061";
        string reserved = "0";
        string accountNumber = GenerateAccountNumber();
        string checkDigits = _random.Next(10, 99).ToString();
        return $"TR{checkDigits}{bankCode}{reserved}{accountNumber}";
    }

    public static string GenerateCardNumber()
    {
        // 16-digit card number starting with 4 (Visa-like)
        string prefix = "4";
        string remaining = string.Concat(Enumerable.Range(0, 15).Select(_ => _random.Next(0, 10)));
        return prefix + remaining;
    }

    public static string GenerateCVV()
    {
        return _random.Next(100, 999).ToString();
    }

    public static string MaskCardNumber(string cardNumber)
    {
        if (cardNumber.Length < 16) return cardNumber;
        return $"**** **** **** {cardNumber[^4..]}";
    }

    public static string MaskTCKimlik(string tc)
    {
        if (tc.Length < 11) return tc;
        return $"*********{tc[^2..]}";
    }

    public static string MaskPhone(string phone)
    {
        if (phone.Length < 4) return phone;
        return $"*******{phone[^4..]}";
    }
}
