using FurGather.Core.Data;
using FurGather.Api.Dtos;
using FurGather.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace FurGather.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventController(AppDbContext _dbContext) : ControllerBase{


    // Read
    [HttpGet]
    public async Task<List<Event>> GetEventsAsync(){
        return _dbContext.Events.ToList();
    }

    [HttpGet]
    public async Task<ActionResult<List<Event>>> GetEventsByLocation(
            [FromQuery] string location
            ){
        throw new NotImplementedException();
    }

    [HttpGet("{eventId}")]
    public async Task<Event> GetEventByIdAsync(int eventId){
        throw new NotImplementedException();
    }

    // Create
    [HttpPost]
    public async Task<IActionResult> CreateEventAsync(CreateEvent newEvent){
        throw new NotImplementedException();
    }

    // Update
    [HttpPut]
    public async Task<IActionResult> UpdateEventAsync(int eventId, Event updatedEvent){
        throw new NotImplementedException();
    }
    
    // Delete
    [HttpDelete]
    public async Task<IActionResult> DeleteEventAsync(int eventId){
        throw new NotImplementedException();
    }

}
