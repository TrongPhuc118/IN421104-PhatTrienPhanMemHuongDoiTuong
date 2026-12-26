namespace EduHub.Ch02.Notifications;

public class NotificationServiceFactory : INotificationServiceFactory
{
    private readonly IReadOnlyDictionary<NotificationChannel, Func<INotificationService>> _creators;

    public NotificationServiceFactory(
        IReadOnlyDictionary<NotificationChannel, Func<INotificationService>> creators)
    {
        _creators = creators;
    }

    public INotificationService Create(NotificationChannel channel)
    {
        if (_creators.TryGetValue(channel, out var creator))
            return creator();

        throw new NotSupportedException($"Notification channel '{channel}' is not supported.");
    }
}
