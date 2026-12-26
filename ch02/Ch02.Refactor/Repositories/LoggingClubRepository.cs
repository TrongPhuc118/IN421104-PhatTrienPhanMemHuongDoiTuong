using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Repositories;

public class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    public LoggingClubRepository(IClubRepository inner, IAppLogger logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public void Add(Club club)
    {
        _logger.Log($"[Repository] Add club: {club.Name} ({club.Id})");
        _inner.Add(club);
    }

    public Club? GetById(Guid id)
    {
        _logger.Log($"[Repository] GetById: {id}");
        return _inner.GetById(id);
    }

    public IReadOnlyList<Club> GetAll()
    {
        var clubs = _inner.GetAll();
        _logger.Log($"[Repository] GetAll returned {clubs.Count} club(s)");
        return clubs;
    }

    public void AddMember(Member member)
    {
        _logger.Log($"[Repository] AddMember: {member.Name} to club {member.ClubId}");
        _inner.AddMember(member);
    }

    public IReadOnlyList<Member> GetMembers(Guid clubId)
    {
        var members = _inner.GetMembers(clubId);
        _logger.Log($"[Repository] GetMembers for club {clubId}: {members.Count} member(s)");
        return members;
    }
}
