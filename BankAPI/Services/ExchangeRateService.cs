using BankAPI.DTOs;
using BankAPI.Helpers;

namespace BankAPI.Services;

// Exchange rate service with fallback data
// Uses a simple approach: tries external API first, falls back to cached/hardcoded rates
public class ExchangeRateService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExchangeRateService> _logger;

    // Cached rates with last update time
    private static List<ExchangeRateResponse> _cachedRates = GetDefaultRates();
    private static DateTime _lastUpdate = DateTime.MinValue;
    private static readonly TimeSpan _cacheExpiry = TimeSpan.FromMinutes(30);

    public ExchangeRateService(HttpClient httpClient, ILogger<ExchangeRateService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ApiResponse<List<ExchangeRateResponse>>> GetExchangeRates()
    {
        // Return cached rates if still fresh
        if (DateTime.UtcNow - _lastUpdate < _cacheExpiry)
            return ApiResponse<List<ExchangeRateResponse>>.Ok(_cachedRates);

        try
        {
            // Try fetching from a free exchange rate API
            // Using exchangerate-api.com free tier (no key needed for this endpoint)
            var response = await _httpClient.GetAsync(
                "https://open.er-api.com/v6/latest/USD");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<ExchangeApiResponse>();
                if (data?.rates != null && data.rates.ContainsKey("TRY"))
                {
                    decimal usdTry = (decimal)data.rates["TRY"];
                    decimal eurTry = data.rates.ContainsKey("EUR")
                        ? (decimal)(data.rates["TRY"] / data.rates["EUR"])
                        : usdTry * 1.08m;
                    decimal gbpTry = data.rates.ContainsKey("GBP")
                        ? (decimal)(data.rates["TRY"] / data.rates["GBP"])
                        : usdTry * 1.27m;

                    _cachedRates = new List<ExchangeRateResponse>
                    {
                        new() { FromCurrency = "USD", ToCurrency = "TRY", Rate = Math.Round(usdTry, 4), LastUpdated = DateTime.UtcNow },
                        new() { FromCurrency = "EUR", ToCurrency = "TRY", Rate = Math.Round(eurTry, 4), LastUpdated = DateTime.UtcNow },
                        new() { FromCurrency = "GBP", ToCurrency = "TRY", Rate = Math.Round(gbpTry, 4), LastUpdated = DateTime.UtcNow }
                    };
                    _lastUpdate = DateTime.UtcNow;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch exchange rates from API, using cached/default rates.");
        }

        // If we still have no fresh rates, use defaults
        if (_lastUpdate == DateTime.MinValue)
        {
            _cachedRates = GetDefaultRates();
            _lastUpdate = DateTime.UtcNow;
        }

        return ApiResponse<List<ExchangeRateResponse>>.Ok(_cachedRates);
    }

    // Default/fallback rates (approximate values)
    private static List<ExchangeRateResponse> GetDefaultRates() => new()
    {
        new() { FromCurrency = "USD", ToCurrency = "TRY", Rate = 38.50m, LastUpdated = DateTime.UtcNow },
        new() { FromCurrency = "EUR", ToCurrency = "TRY", Rate = 41.20m, LastUpdated = DateTime.UtcNow },
        new() { FromCurrency = "GBP", ToCurrency = "TRY", Rate = 48.75m, LastUpdated = DateTime.UtcNow }
    };

    // Simple DTO for the external API response
    private class ExchangeApiResponse
    {
        public string? result { get; set; }
        public Dictionary<string, double> rates { get; set; } = new();
    }
}
