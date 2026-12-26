using EduHub.Application.CheckIns;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace EduHub.Tests.CheckIns;

public class QrTokenServiceTests
{
    private readonly ManualClock _clock = new(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

    private QrTokenService CreateService()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["QrSettings:Secret"] = "test-qr-secret-key-at-least-32-bytes-long!"
            })
            .Build();
        return new QrTokenService(config, _clock);
    }

    [Fact]
    public void Validate_FreshToken_IsValidAndReturnsEventId()
    {
        var service = CreateService();
        var expectedEventId = Guid.NewGuid();
        var qr = service.Generate(expectedEventId);

        var status = service.Validate(qr.Payload, out var actualEventId);

        Assert.Equal(QrValidation.Valid, status);
        Assert.Equal(expectedEventId, actualEventId);
    }

    [Fact]
    public void Validate_After15Minutes_IsExpired()
    {
        var service = CreateService();
        var qr = service.Generate(Guid.NewGuid());

        _clock.Advance(TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(1));

        var status = service.Validate(qr.Payload, out _);

        Assert.Equal(QrValidation.Expired, status);
    }

    [Fact]
    public void Validate_TamperedBody_IsInvalid()
    {
        var service = CreateService();
        var qr1 = service.Generate(Guid.NewGuid());
        var qr2 = service.Generate(Guid.NewGuid());

        var tampered = $"{qr1.Payload.Split('.')[0]}.{qr2.Payload.Split('.')[1]}";

        var status = service.Validate(tampered, out _);

        Assert.Equal(QrValidation.Invalid, status);
    }
}
