using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class EventService
{
    private readonly IClubRepository _repository;
    private readonly List<IEventObserver> _observers = new();

    public EventService(IClubRepository repository, IEnumerable<IEventObserver>? observers = null)
    {
        _repository = repository;
        if (observers is not null)
            _observers.AddRange(observers);
    }

    public void Subscribe(IEventObserver observer) => _observers.Add(observer);

    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = _repository.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found.");

        var ev = new Event
        {
            Id = Guid.NewGuid(),
            ClubId = clubId,
            Title = title,
            Date = date
        };

        var members = _repository.GetMembers(clubId);
        foreach (var observer in _observers)
        {
            observer.OnEventCreated(ev, club, members);
        }

        return ev;
    }

    public bool RegisterMember(Event ev, Guid memberId) => ev.Register(memberId);

    public void CheckInMember(Event ev, Guid memberId) => ev.CheckIn(memberId);
}
