
using Microsoft.EntityFrameworkCore;

namespace FurGather.Api.Models;

[Index(nameof(StartTimeUtc))]
public class Event
{
    // Host Info
    public int Id { get; set; } = -1;
    public int HostId { get; set; } = -1;
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public ApplicationUser Host { get; set; } = null!;
    
    // Event Info 
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    
    //All times stored as UTC for later conversion on user's local time zone
    public DateTime? StartTimeUtc { get; set; } = null;
    public DateTime? EndTimeUtc { get; set; } = null;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    
    // Null for online events
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }
    public string? Address { get; set; }
    public string? VenueName { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    // Restrictions
    public int? Capacity { get; set; } = null; // null = unlimited capacity
    public int? MinimumAge { get; set; } = null; // null = no minimum MinimumAge

    public List<EventRsvp> Rsvps { get; set; } = [];
    public List<EventPhoto> Photos { get; set; } = [];
}

public enum RsvpStatus
{
    Going = 0,
    Interested = 1,
    Waitlisted = 2
}

[PrimaryKey(nameof(EventId), nameof(UserId))]
public class EventRsvp{
    public int EventId { get; set; } = -1;
    public Event Event { get; set; } = null!;
    public int? UserId { get; set; } // null for anonymous RSVP
    public string? RsvpName { get; set; } // null for registered user RSVP
    public ApplicationUser? User { get; set; }
    public RsvpStatus Status { get; set; } = RsvpStatus.Interested;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

[Index(nameof(EventId))]
public class EventPhoto{
    public int Id { get; set; } = -1; 

    public Event Event { get; set; } = null!;
    public int EventId { get; set; } = -1;

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public ApplicationUser UploadedBy { get; set; } = null!;
    public int UploadedById { get; set; } = -1;
   
    public required string StorageKey { get; set; }
    
    // Image Metadata
    public string? AltText { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int SortOrder { get; set; } // lowest = cover EventPhoto
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
