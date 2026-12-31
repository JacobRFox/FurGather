using FurGather.Core.Data;
using FurGather.Api.Dtos;
using FurGather.Core.Models;
using Microsoft.AspNetCore.Mvc;
using FurGather.Core.Services.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace FurGather.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventController(IEventsService _eventsService) : ControllerBase{


    // Read
    [HttpGet]
    public async Task<IEnumerable<Event>> GetEventsAsync(){
       return await _eventsService.ListEventsAsync(new EventSearch(){
            Page = 0,
            PageSize = 10

       }); 
    }

    [HttpGet("{eventId}")]
    public async Task<Event> GetEventByIdAsync(int eventId){
        return await _eventsService.GetEventByIdAsync(eventId);
    }

    // Create
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateEventAsync(CreateEvent newEvent){
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(userId == null){
            return Unauthorized();
        }

        var createdEvent = newEvent.ToEvent();
        createdEvent.HostId = userId;
        await _eventsService.CreateEventAsync(createdEvent);
        return Ok();
    }

    // Update
    [HttpPut]
    public async Task<IActionResult> UpdateEventAsync(Event updatedEvent){
        await _eventsService.UpdateEventAsync(updatedEvent);
        return Ok();
    }
    
    // Delete
    [HttpDelete]
    public async Task<IActionResult> DeleteEventAsync(int eventId){
        await _eventsService.DeleteEventAsync(eventId);
        return Ok();
    }

}
