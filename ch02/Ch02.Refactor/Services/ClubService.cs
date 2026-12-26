using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class ClubService
{
    private readonly IClubRepository _repository;
    private readonly INotificationServiceFactory _notificationFactory;
    private readonly IAppLogger _logger;

    public ClubService(
        IClubRepository repository,
        INotificationServiceFactory notificationFactory,
        IAppLogger logger)
    {
        _repository = repository;
        _notificationFactory = notificationFactory;
        _logger = logger;
    }

    public Club CreateClub(
        string name,
        string description,
        string presidentEmail,
        NotificationChannel channel = NotificationChannel.Email)
    {
        var club = Club.Create(name, description);
        _repository.Add(club);
        _logger.Log($"Club created: {club.Name}");

        var notifier = _notificationFactory.Create(channel);
        notifier.Send(presidentEmail, $"Club '{club.Name}' has been created.");

        return club;
    }

    public Member AddMemberToClub(
        Guid clubId,
        string memberName,
        string email,
        NotificationChannel channel = NotificationChannel.Email)
    {
        var club = _repository.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found.");

        var currentMembers = _repository.GetMembers(clubId);
        if (!club.HasRoom(currentMembers.Count))
            throw new InvalidOperationException($"Club is full (max {Club.MaxMembers} members).");

        var member = new Member
        {
            Id = Guid.NewGuid(),
            Name = memberName,
            Email = email,
            ClubId = clubId
        };

        _repository.AddMember(member);
        _logger.Log($"Member {member.Name} joined {club.Name}");

        var notifier = _notificationFactory.Create(channel);
        notifier.Send(email, $"Welcome to {club.Name}, {member.Name}!");

        return member;
    }

    public IReadOnlyList<Club> GetAllClubs() => _repository.GetAll();
}
