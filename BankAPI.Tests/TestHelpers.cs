using BankAPI.Data;
using BankAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace BankAPI.Tests;

internal static class TestHelpers
{
    // Fresh InMemory DB per test (unique name) so tests stay isolated.
    // InMemory provider doesn't support transactions; suppress the warning
    // so services calling BeginTransactionAsync work in tests.
    public static BankDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<BankDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new BankDbContext(options);
    }

    public static IConfiguration CreateConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "TEST_ONLY_KEY_ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890",
                ["Jwt:Issuer"] = "BankAPI",
                ["Jwt:Audience"] = "BankApp"
            })
            .Build();

    // Stub email service — never actually sends, IsConfigured toggles demo mode.
    public sealed class FakeEmailService : IEmailService
    {
        public bool IsConfigured { get; set; } = false;
        public List<(string To, string Subject, string Body)> Sent { get; } = new();

        public Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            Sent.Add((toEmail, subject, body));
            return Task.FromResult(IsConfigured);
        }
    }

    public static GmailEmailService CreateNullEmailService() =>
        new(new ConfigurationBuilder().Build(), NullLogger<GmailEmailService>.Instance);
}
