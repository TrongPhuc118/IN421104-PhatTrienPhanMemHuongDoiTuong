using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    [Fact]
    public async Task Register_WhenEventNotFull_CreatesRegistration()
    {
        var ev = Event.Create("Hackathon", Guid.NewGuid(), DateTime.UtcNow.AddDays(1), 10);
        var memberId = Guid.NewGuid();
        var mockEvents = new Mock<IEventRepository>();
        var mockRegs = new Mock<IRegistrationRepository>();
        mockEvents.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        mockRegs.Setup(r => r.ExistsAsync(ev.Id, memberId, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        mockRegs.Setup(r => r.CountByEventAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(5);
        var handler = new RegisterForEventCommandHandler(mockEvents.Object, mockRegs.Object);

        var result = await handler.HandleAsync(new RegisterForEventCommand(ev.Id, memberId));

        result.EventId.Should().Be(ev.Id);
        result.MemberId.Should().Be(memberId);
        result.Status.Should().Be("Confirmed");
        mockRegs.Verify(
            r => r.AddAsync(It.Is<Registration>(reg => reg.EventId == ev.Id && reg.MemberId == memberId), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Register_WhenEventFull_ThrowsException()
    {
        var ev = Event.Create("Hackathon", Guid.NewGuid(), DateTime.UtcNow.AddDays(1), 10);
        var memberId = Guid.NewGuid();
        var mockEvents = new Mock<IEventRepository>();
        var mockRegs = new Mock<IRegistrationRepository>();
        mockEvents.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        mockRegs.Setup(r => r.ExistsAsync(ev.Id, memberId, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        mockRegs.Setup(r => r.CountByEventAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(10);
        var handler = new RegisterForEventCommandHandler(mockEvents.Object, mockRegs.Object);

        var act = () => handler.HandleAsync(new RegisterForEventCommand(ev.Id, memberId));

        await act.Should().ThrowAsync<InvalidOperationException>();
        mockRegs.Verify(r => r.AddAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsException()
    {
        var ev = Event.Create("Hackathon", Guid.NewGuid(), DateTime.UtcNow.AddDays(1), 10);
        var memberId = Guid.NewGuid();
        var mockEvents = new Mock<IEventRepository>();
        var mockRegs = new Mock<IRegistrationRepository>();
        mockEvents.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        mockRegs.Setup(r => r.ExistsAsync(ev.Id, memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new RegisterForEventCommandHandler(mockEvents.Object, mockRegs.Object);

        var act = () => handler.HandleAsync(new RegisterForEventCommand(ev.Id, memberId));

        await act.Should().ThrowAsync<InvalidOperationException>();
        mockRegs.Verify(r => r.AddAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
