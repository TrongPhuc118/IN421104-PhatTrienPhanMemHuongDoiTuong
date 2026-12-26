using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = new();
    private readonly List<Member> _members = new();

    public void Add(Club club) => _clubs.Add(club);

    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);

    public IReadOnlyList<Club> GetAll() => _clubs.AsReadOnly();

    public void AddMember(Member member) => _members.Add(member);

    public IReadOnlyList<Member> GetMembers(Guid clubId) =>
        _members.Where(m => m.ClubId == clubId).ToList().AsReadOnly();
}
