using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FurGather.Core.Models;

namespace FurGather.Core.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{

    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventRsvp> EventRsvps => Set<EventRsvp>();
    public DbSet<EventPhoto> EventPhotos => Set<EventPhoto>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
}
