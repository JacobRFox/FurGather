using FurGather.Core.Models;

namespace FurGather.Core.Services.Interfaces;

public interface IEventsService{
    Task<Event> GetEventByIdAsync(int eventId);
    Task<IEnumerable<Event>> ListEventsAsync(EventSearch search);
    Task CreateEventAsync(Event newEvent);
    Task DeleteEventAsync(int eventId);
    Task UpdateEventAsync(Event updatedEvent);
}

public class EventSearch{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
