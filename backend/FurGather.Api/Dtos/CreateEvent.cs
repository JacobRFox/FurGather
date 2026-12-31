using FurGather.Core.Models;

namespace FurGather.Api.Dtos;

public class CreateEvent{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required DateTime StartTime { get; set; }
    public required DateTime EndTime { get; set; }
    public required string VenueName { get; set; }
    public int? Capacity { get; set; }
    public string? Address { get; set; }
    public int? MinimumAge { get; set; }

    public Event ToEvent(){
        return new Event{
            Title = Title,
            Description = Description,
            StartTimeUtc = StartTime.ToUniversalTime(),
            EndTimeUtc = EndTime.ToUniversalTime(),
            VenueName = VenueName,
            MinimumAge = MinimumAge,
            Address = Address,
            Capacity = Capacity};
    }
}


