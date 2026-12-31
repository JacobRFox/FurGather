using FurGather.Core.Data;
using FurGather.Core.Services.Interfaces;
using FurGather.Core.Models;

namespace FurGather.Core.Services;

public class EventsService(AppDbContext _dbContext) : IEventsService{
    public async Task<Event> GetEventByIdAsync(int id){
        // Implementation to retrieve an event by its ID
        return _dbContext.Events.FirstOrDefault(e => e.Id == id)!;
    }

    public async Task<IEnumerable<Event>> ListEventsAsync(EventSearch eventSearch){
        // Paged event search
        return _dbContext.Events
            .Skip((eventSearch.Page - 1) * eventSearch.PageSize)
            .Take(eventSearch.PageSize);

    } 

    public async Task CreateEventAsync(Event newEvent){
        // Implementation to create a new event
        _dbContext.Events.Add(newEvent);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateEventAsync(Event updatedEvent){
        // Implementation to update an existing event
        _dbContext.Events.Update(updatedEvent);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteEventAsync(int id){
        // Implementation to delete an event by its ID
        _dbContext.Events.Remove(new Event { Id = id });
        await _dbContext.SaveChangesAsync();
    }
}
