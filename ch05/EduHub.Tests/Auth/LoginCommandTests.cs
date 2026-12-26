using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class LoginCommandTests
{
    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsToken()
    {
        var member = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(member.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify("Member@123", member.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(member)).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);

        var result = await handler.HandleAsync(new LoginCommand(member.Email, "Member@123"));

        Assert.Equal("jwt-token", result.AccessToken);
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        Assert.Equal(3600, result.ExpiresIn);
        Assert.Equal("Bearer", result.TokenType);
        Assert.Single(store.Tokens);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ThrowsUnauthorized()
    {
        var member = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(member.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify("Wrong@123", member.PasswordHash)).Returns(false);

        var tokens = new Mock<ITokenService>();
        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.HandleAsync(new LoginCommand(member.Email, "Wrong@123")));

        Assert.Empty(store.Tokens);
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hasher = new Argon2PasswordHasher();

        var hash1 = hasher.Hash("Secret@123");
        var hash2 = hasher.Hash("Secret@123");

        Assert.NotEqual(hash1, hash2);
        Assert.True(hasher.Verify("Secret@123", hash1));
        Assert.False(hasher.Verify("Wrong@123", hash1));
        Assert.False(hasher.Verify("Secret@123", "malformed-hash"));
    }
}
