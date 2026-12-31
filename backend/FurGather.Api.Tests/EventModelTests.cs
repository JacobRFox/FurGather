using FurGather.Core.Data;
using FurGather.Core.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FurGather.Api.Tests;

// Uses in-memory SQLite, so app.db is never touched
public sealed class EventModelTests : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly AppDbContext _db;

    public EventModelTests()
    {
        _connection.Open();
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Theory]
    [InlineData(typeof(Event), nameof(Event.Host), nameof(Event.HostId))]
    [InlineData(typeof(EventRsvp), nameof(EventRsvp.User), nameof(EventRsvp.UserId))]
    [InlineData(typeof(EventPhoto), nameof(EventPhoto.UploadedBy), nameof(EventPhoto.UploadedById))]
    public void User_relationships_use_the_declared_id_property(Type entity, string navigation, string idProperty)
    {
        var foreignKey = _db.Model.FindEntityType(entity)!.FindNavigation(navigation)!.ForeignKey;

        Assert.Equal(idProperty, Assert.Single(foreignKey.Properties).Name);
    }

    [Fact]
    public async Task Each_saved_event_gets_its_own_id()
    {
        await _db.Database.EnsureCreatedAsync();
        var host = new ApplicationUser { UserName = "host" };
        var first = new Event { Title = "First", Host = host };
        var second = new Event { Title = "Second", Host = host };

        _db.Events.Add(first);
        await _db.SaveChangesAsync();
        _db.Events.Add(second);
        await _db.SaveChangesAsync();

        Assert.True(first.Id > 0);
        Assert.NotEqual(first.Id, second.Id);
    }
}
