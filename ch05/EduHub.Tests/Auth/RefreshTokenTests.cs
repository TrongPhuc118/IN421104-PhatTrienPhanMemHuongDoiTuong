using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class RefreshTokenTests
{
    private static (LoginCommandHandler Login, RefreshCommandHandler Refresh, InMemoryRefreshTokenStore Store, ManualClock Clock, Account Member) CreateSut()
    {
        var member = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(member.Email, It.IsAny<CancellationToken>())).ReturnsAsync(member);
        accounts.Setup(a => a.FindByIdAsync(member.Id, It.IsAny<CancellationToken>())).ReturnsAsync(member);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), member.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(member)).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

        return (
            new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock),
            new RefreshCommandHandler(accounts.Object, tokens.Object, store, clock),
            store,
            clock,
            member);
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewPairAndRevokesOld()
    {
        var (login, refresh, store, _, member) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(member.Email, "Member@123"));

        var rotated = await refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        Assert.NotEqual(initial.RefreshToken, rotated.RefreshToken);
        Assert.Equal("jwt-token", rotated.AccessToken);
        var oldToken = await store.FindByHashAsync(RefreshTokens.Hash(initial.RefreshToken));
        Assert.NotNull(oldToken);
        Assert.True(oldToken.IsRevoked);
    }

    [Fact]
    public async Task Refresh_ReusingOldToken_RevokesWholeSession()
    {
        var (login, refresh, _, _, member) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(member.Email, "Member@123"));
        var rotated = await refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            refresh.HandleAsync(new RefreshCommand(initial.RefreshToken)));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            refresh.HandleAsync(new RefreshCommand(rotated.RefreshToken)));
    }

    [Fact]
    public async Task Refresh_AfterExpiry_IsRejected()
    {
        var (login, refresh, _, clock, member) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(member.Email, "Member@123"));

        clock.Advance(TimeSpan.FromDays(8));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            refresh.HandleAsync(new RefreshCommand(initial.RefreshToken)));
    }
}
