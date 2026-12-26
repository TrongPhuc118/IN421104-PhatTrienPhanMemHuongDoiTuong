using EduHub.Ch02.Domain;
using EduHub.Ch02.Notifications;

namespace EduHub.Ch02.Patterns.Observers;

public class EmailNotifier : IEventObserver
{
    private readonly INotificationService _notificationService;

    public EmailNotifier(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public void OnEventCreated(Event ev, Club club, IReadOnlyList<Member> members)
    {
        foreach (var member in members)
        {
            _notificationService.Send(
                member.Email,
                $"New event '{ev.Title}' at {club.Name} on {ev.Date:yyyy-MM-dd}");
        }
    }
}
