using EventEase.Shared;

public class EventService
{
    private readonly List<Event> _events = new()
    {
        new Event { Id = 1, Name = "Corporate Gala", Date = DateTime.Today.AddDays(10), Location = "Grand Hall", Description = "Annual corporate gala event." },
        new Event { Id = 2, Name = "Tech Conference", Date = DateTime.Today.AddDays(30), Location = "Convention Center", Description = "Latest in tech and innovation." }
    };

    public Task<List<Event>> GetEventsAsync() => Task.FromResult(_events);

    public Task<Event?> GetEventByIdAsync(int id) =>
        Task.FromResult(_events.FirstOrDefault(e => e.Id == id));
}