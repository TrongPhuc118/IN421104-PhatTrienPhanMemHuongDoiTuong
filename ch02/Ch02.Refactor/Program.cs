using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

IAppLogger logger = new FileAppLogger("club-log.txt");

IClubRepository innerRepository = new InMemoryClubRepository();
IClubRepository repository = new LoggingClubRepository(innerRepository, logger);

INotificationServiceFactory notificationFactory = new NotificationServiceFactory(
    new Dictionary<NotificationChannel, Func<INotificationService>>
    {
        [NotificationChannel.Email] = () => new EmailNotificationService(),
        [NotificationChannel.Sms] = () => new SmsNotificationService(),
        [NotificationChannel.Slack] = () => new SlackNotificationService()
    });

var clubService = new ClubService(repository, notificationFactory, logger);

var eventService = new EventService(repository, new IEventObserver[]
{
    new EmailNotifier(notificationFactory.Create(NotificationChannel.Email)),
    new LogNotifier(logger)
});

var reportService = new ReportService(repository, logger);

Console.WriteLine("=== Demo EduHub Ch02 (SOLID + 4 Design Patterns) ===");

var techClub = clubService.CreateClub(
    "Tech Club",
    "Câu lạc bộ công nghệ",
    "president@gmail.com",
    NotificationChannel.Email);

var memberA = clubService.AddMemberToClub(
    techClub.Id,
    "Nguyễn Văn A",
    "a@student.dthu.edu.vn",
    NotificationChannel.Slack);

clubService.AddMemberToClub(
    techClub.Id,
    "Trần Thị B",
    "0901234567",
    NotificationChannel.Sms);

var workshop = eventService.CreateEvent(
    techClub.Id,
    "Workshop SOLID",
    new DateTime(2026, 11, 20));

eventService.RegisterMember(workshop, memberA.Id);
eventService.CheckInMember(workshop, memberA.Id);

Console.WriteLine();
Console.WriteLine(reportService.Generate(new ConsoleReportStrategy()));

Console.WriteLine();
Console.WriteLine("=== CSV Report ===");
Console.WriteLine(reportService.Generate(new CsvReportStrategy()));
