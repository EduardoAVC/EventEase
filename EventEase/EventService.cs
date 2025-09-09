using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventEase.Models;

public class EventService
{
    private readonly List<Event> _events = new()
    {
        new Event { Id = 1, Name = "Corporate Gala", Date = DateTime.Today.AddDays(10), Location = "Grand Hall", Description = "Annual corporate gala event." },
        new Event { Id = 2, Name = "Tech Conference", Date = DateTime.Today.AddDays(30), Location = "Convention Center", Description = "Latest in tech and innovation." }
    };

    private readonly Dictionary<int, List<string>> _eventAttendance = new();

    public Task<List<Event>> GetEventsAsync() => Task.FromResult(_events);

    public Task<Event?> GetEventByIdAsync(int id) =>
        Task.FromResult(_events.FirstOrDefault(e => e.Id == id));

    public Task<bool> RegisterForEventAsync(int eventId, RegistrationModel registration)
    {
        if (!_eventAttendance.ContainsKey(eventId))
            _eventAttendance[eventId] = new List<string>();

        if (_eventAttendance[eventId].Contains(registration.Email))
            return Task.FromResult(false); // Already registered

        _eventAttendance[eventId].Add(registration.Email);
        return Task.FromResult(true);
    }

    public Task<int> GetAttendanceCountAsync(int eventId)
    {
        if (_eventAttendance.TryGetValue(eventId, out var attendees))
            return Task.FromResult(attendees.Count);
        return Task.FromResult(0);
    }
}