using EduHub.Domain.Entities;
using FluentAssertions;

namespace EduHub.Tests.Events;

public class CheckInTests
{
    [Fact]
    public void Verify_FirstTime_SetsIsVerifiedTrue()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var utcNow = new DateTime(2026, 12, 27, 9, 0, 0, DateTimeKind.Utc);

        checkIn.Verify(utcNow);

        checkIn.IsVerified.Should().BeTrue();
        checkIn.CheckedInAt.Should().Be(utcNow);
    }

    [Fact]
    public void Verify_SecondTime_ThrowsInvalidOperation()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var firstTime = new DateTime(2026, 12, 27, 9, 0, 0, DateTimeKind.Utc);
        checkIn.Verify(firstTime);

        var act = () => checkIn.Verify(firstTime.AddMinutes(5));

        act.Should().Throw<InvalidOperationException>();
    }
}
