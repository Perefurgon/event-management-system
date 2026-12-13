using EventManagement.Shared.Models;

namespace EventManagement.Api.Data;

/// <summary>
/// Временное хранилище в памяти (заглушка). Заменяется на EF Core + БД в полной версии.
/// </summary>
public class InMemoryStore
{
    private readonly List<Event> _events = new()
    {
        new Event { Id = 1, Title = "Демо-конференция", StartsAt = DateTime.UtcNow.AddDays(7), Location = "Минск", Capacity = 100 }
    };
    private int _nextEventId = 2;
    private int _nextRegistrationId = 1;

    public IReadOnlyList<Event> Events => _events;

    public Event Add(Event e)
    {
        e.Id = _nextEventId++;
        _events.Add(e);
        return e;
    }

    public bool Update(int id, Event e)
    {
        var existing = _events.FirstOrDefault(x => x.Id == id);
        if (existing is null) return false;
        existing.Title = e.Title;
        existing.Description = e.Description;
        existing.StartsAt = e.StartsAt;
        existing.Location = e.Location;
        existing.Capacity = e.Capacity;
        return true;
    }

    public bool Delete(int id)
    {
        var existing = _events.FirstOrDefault(x => x.Id == id);
        return existing is not null && _events.Remove(existing);
    }

    public Registration? Register(int eventId, Registration r)
    {
        var ev = _events.FirstOrDefault(x => x.Id == eventId);
        if (ev is null) return null;
        r.Id = _nextRegistrationId++;
        r.EventId = eventId;
        ev.Registrations.Add(r);
        return r;
    }
}
