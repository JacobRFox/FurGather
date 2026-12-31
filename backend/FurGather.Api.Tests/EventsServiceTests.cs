using FurGather.Core.Data;
using FurGather.Core.Models;
using FurGather.Core.Services;
using FurGather.Core.Services.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FurGather.Api.Tests;

// Uses in-memory SQLite, so app.db is never touched.
// Each operation gets its own context, as each request does in the API.
public sealed class EventsServiceTests : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly DbContextOptions<AppDbContext> _options;
    private readonly string _hostId;

    public EventsServiceTests()
    {
        _connection.Open();
        _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

        using var db = new AppDbContext(_options);
        db.Database.EnsureCreated();
        var host = new ApplicationUser { UserName = "host" };
        db.Users.Add(host);
        db.SaveChanges();
        _hostId = host.Id;
    }

    public void Dispose() => _connection.Dispose();

    [Fact]
    public async Task Get_returns_the_event_with_the_given_id()
    {
        var ids = await SeedAsync("First", "Second");

        var found = await WithServiceAsync(s => s.GetEventByIdAsync(ids[1]));

        Assert.Equal(ids[1], found.Id);
        Assert.Equal("Second", found.Title);
    }

    [Fact]
    public async Task Get_returns_null_when_the_event_does_not_exist()
    {
        await SeedAsync("First");

        Assert.Null(await WithServiceAsync(s => s.GetEventByIdAsync(999)));
    }

    [Fact]
    public async Task List_returns_nothing_when_there_are_no_events()
    {
        Assert.Empty(await ListTitlesAsync(new EventSearch()));
    }

    [Fact]
    public async Task List_returns_at_most_ten_events_by_default()
    {
        await SeedAsync([.. Enumerable.Range(1, 11).Select(i => $"Event {i}")]);

        Assert.Equal(10, (await ListTitlesAsync(new EventSearch())).Count);
    }

    // The order is unspecified, so this checks the pages together rather than each page's contents
    [Fact]
    public async Task List_pages_cover_every_event_exactly_once()
    {
        string[] titles = ["A", "B", "C", "D", "E"];
        await SeedAsync(titles);

        var first = await ListTitlesAsync(new EventSearch { Page = 1, PageSize = 2 });
        var second = await ListTitlesAsync(new EventSearch { Page = 2, PageSize = 2 });
        var last = await ListTitlesAsync(new EventSearch { Page = 3, PageSize = 2 });

        Assert.Equal(2, first.Count);
        Assert.Equal(2, second.Count);
        Assert.Single(last);
        Assert.Equal(titles, first.Concat(second).Concat(last).Order());
    }

    [Fact]
    public async Task List_returns_nothing_past_the_last_page()
    {
        await SeedAsync("A", "B");

        Assert.Empty(await ListTitlesAsync(new EventSearch { Page = 2, PageSize = 2 }));
    }

    [Fact]
    public async Task Create_saves_the_event()
    {
        var start = new DateTime(2030, 6, 1, 18, 0, 0, DateTimeKind.Utc);
        var newEvent = new Event
        {
            HostId = _hostId,
            Title = "Picnic",
            Description = "Bring snacks",
            StartTimeUtc = start,
            EndTimeUtc = start.AddHours(3),
            VenueName = "Park",
            Capacity = 25,
            MinimumAge = 18,
        };

        await WithServiceAsync(s => s.CreateEventAsync(newEvent));

        var saved = Assert.Single(await SavedEventsAsync());
        Assert.Equal(newEvent.Id, saved.Id);
        Assert.Equal(_hostId, saved.HostId);
        Assert.Equal("Picnic", saved.Title);
        Assert.Equal("Bring snacks", saved.Description);
        Assert.Equal(start, saved.StartTimeUtc);
        Assert.Equal(start.AddHours(3), saved.EndTimeUtc);
        Assert.Equal("Park", saved.VenueName);
        Assert.Equal(25, saved.Capacity);
        Assert.Equal(18, saved.MinimumAge);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("no-such-user")]
    public async Task Create_fails_without_an_existing_host(string? hostId)
    {
        var newEvent = new Event { HostId = hostId!, Title = "Picnic" };

        await Assert.ThrowsAsync<DbUpdateException>(() => WithServiceAsync(s => s.CreateEventAsync(newEvent)));

        Assert.Empty(await SavedEventsAsync());
    }

    [Fact]
    public async Task Update_changes_only_the_given_event()
    {
        var ids = await SeedAsync("First", "Second");

        await WithServiceAsync(s => s.UpdateEventAsync(
            new Event { Id = ids[0], HostId = _hostId, Title = "Renamed", Capacity = 5 }));

        var saved = await SavedEventsAsync();
        Assert.Equal(["Renamed", "Second"], saved.Select(e => e.Title));
        Assert.Equal(5, saved[0].Capacity);
        Assert.Null(saved[1].Capacity);
    }

    [Fact]
    public async Task Update_fails_when_the_event_does_not_exist()
    {
        var missing = new Event { Id = 999, HostId = _hostId, Title = "Ghost" };

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => WithServiceAsync(s => s.UpdateEventAsync(missing)));

        Assert.Empty(await SavedEventsAsync());
    }

    [Fact]
    public async Task Delete_removes_only_the_given_event()
    {
        var ids = await SeedAsync("First", "Second");

        await WithServiceAsync(s => s.DeleteEventAsync(ids[0]));

        Assert.Equal(ids[1], Assert.Single(await SavedEventsAsync()).Id);
    }

    [Fact]
    public async Task Delete_also_removes_the_events_rsvps_and_photos()
    {
        var id = (await SeedAsync("First"))[0];
        await using (var db = new AppDbContext(_options))
        {
            db.EventRsvps.Add(new EventRsvp { EventId = id, UserId = _hostId });
            db.EventPhotos.Add(new EventPhoto { EventId = id, UploadedById = _hostId, StorageKey = "events/1/a.webp" });
            await db.SaveChangesAsync();
        }

        await WithServiceAsync(s => s.DeleteEventAsync(id));

        await using var check = new AppDbContext(_options);
        Assert.Empty(await check.EventRsvps.ToListAsync());
        Assert.Empty(await check.EventPhotos.ToListAsync());
    }

    [Fact]
    public async Task Delete_fails_when_the_event_does_not_exist()
    {
        await SeedAsync("First");

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => WithServiceAsync(s => s.DeleteEventAsync(999)));

        Assert.Single(await SavedEventsAsync());
    }

    private async Task<List<int>> SeedAsync(params string[] titles)
    {
        await using var db = new AppDbContext(_options);
        var events = titles.Select(title => new Event { Title = title, HostId = _hostId }).ToList();
        db.Events.AddRange(events);
        await db.SaveChangesAsync();
        return [.. events.Select(e => e.Id)];
    }

    private async Task<List<Event>> SavedEventsAsync()
    {
        await using var db = new AppDbContext(_options);
        return await db.Events.OrderBy(e => e.Id).ToListAsync();
    }

    // The service returns a lazy query, so it has to be read before the context is disposed
    private Task<List<string>> ListTitlesAsync(EventSearch search) =>
        WithServiceAsync(async s => (await s.ListEventsAsync(search)).Select(e => e.Title).ToList());

    private async Task WithServiceAsync(Func<EventsService, Task> action)
    {
        await using var db = new AppDbContext(_options);
        await action(new EventsService(db));
    }

    private async Task<T> WithServiceAsync<T>(Func<EventsService, Task<T>> action)
    {
        await using var db = new AppDbContext(_options);
        return await action(new EventsService(db));
    }
}
