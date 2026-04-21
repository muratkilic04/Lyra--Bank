using BankAPI.DTOs;
using BankAPI.Entities;
using BankAPI.Services;

namespace BankAPI.Tests;

public class AuthServiceTests
{
    private static AuthService CreateService(out BankAPI.Data.BankDbContext db,
                                              TestHelpers.FakeEmailService? email = null)
    {
        db = TestHelpers.CreateDb();
        return new AuthService(db, TestHelpers.CreateConfig(), email ?? new TestHelpers.FakeEmailService());
    }

    [Fact]
    public async Task Login_WithUnknownTC_ReturnsFail()
    {
        var svc = CreateService(out _);
        var result = await svc.Login(new LoginRequest { TCKimlikNo = "11111111111", Password = "x" });

        Assert.False(result.Success);
        Assert.Contains("Invalid", result.Message);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsFail()
    {
        var svc = CreateService(out var db);
        db.Users.Add(new User
        {
            TCKimlikNo = "12345678901",
            FirstName = "Test", LastName = "User",
            Email = "t@e.com", Phone = "05001112233",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPass123"),
            Role = "User"
        });
        await db.SaveChangesAsync();

        var result = await svc.Login(new LoginRequest { TCKimlikNo = "12345678901", Password = "wrong" });

        Assert.False(result.Success);
    }

    [Fact]
    public async Task Login_WithCorrectCredentials_ReturnsToken()
    {
        var svc = CreateService(out var db);
        db.Users.Add(new User
        {
            TCKimlikNo = "12345678901",
            FirstName = "Ada", LastName = "Lovelace",
            Email = "a@l.com", Phone = "05001112233",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Pw123456"),
            Role = "User"
        });
        await db.SaveChangesAsync();

        var result = await svc.Login(new LoginRequest { TCKimlikNo = "12345678901", Password = "Pw123456" });

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.False(string.IsNullOrEmpty(result.Data!.Token));
        Assert.Equal("Ada Lovelace", result.Data.FullName);
    }

    [Fact]
    public async Task Register_WithInvalidTCLength_ReturnsFail()
    {
        var svc = CreateService(out _);
        var result = await svc.Register(new RegisterRequest
        {
            TCKimlikNo = "123",
            FirstName = "A", LastName = "B",
            Email = "a@b.com", Phone = "05000000000",
            Password = "Pw123456"
        });

        Assert.False(result.Success);
        Assert.Contains("11 digits", result.Message);
    }

    [Fact]
    public async Task Register_WithDuplicateTC_ReturnsFail()
    {
        var svc = CreateService(out var db);
        db.Users.Add(new User
        {
            TCKimlikNo = "12345678901",
            FirstName = "Existing", LastName = "User",
            Email = "x@y.com", Phone = "05009998877",
            PasswordHash = "hash", Role = "User"
        });
        await db.SaveChangesAsync();

        var result = await svc.Register(new RegisterRequest
        {
            TCKimlikNo = "12345678901",
            FirstName = "New", LastName = "User",
            Email = "n@u.com", Phone = "05001112233",
            Password = "Pw123456"
        });

        Assert.False(result.Success);
        Assert.Contains("already registered", result.Message);
    }

    [Fact]
    public async Task Register_WithoutVerifiedPhone_ReturnsFail()
    {
        var svc = CreateService(out _);
        var result = await svc.Register(new RegisterRequest
        {
            TCKimlikNo = "12345678901",
            FirstName = "New", LastName = "User",
            Email = "n@u.com", Phone = "05001112233",
            Password = "Pw123456"
        });

        Assert.False(result.Success);
        Assert.Contains("not been verified", result.Message);
    }
}
