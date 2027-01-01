using FurGather.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FurGather.Api.Tests.Postgres;

// Checks the migrations and the model against a real Postgres server.
[Collection("Postgres")]
[Trait("Category", "Integration")]
public sealed class PostgresSchemaTests(PostgresFixture postgres)
{
    [Fact]
    public async Task Migrations_apply_cleanly_to_an_empty_database()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using var db = PostgresFixture.CreateContext(connectionString);

        await db.Database.MigrateAsync();

        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        Assert.Equal(db.Database.GetMigrations(), await db.Database.GetAppliedMigrationsAsync());
    }

    // Fails when a model class changes without a new migration being added.
    [Fact]
    public async Task Model_has_no_changes_missing_from_the_migrations()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using var db = PostgresFixture.CreateContext(connectionString);

        Assert.False(db.Database.HasPendingModelChanges(),
            "The model has changed since the last migration. Run `dotnet ef migrations add <Name>`.");
    }

    [Fact]
    public async Task Event_times_round_trip_as_utc()
    {
        var connectionString = await postgres.CreateMigratedDatabaseAsync();
        var start = new DateTime(2030, 6, 1, 18, 30, 15, DateTimeKind.Utc);
        var end = start.AddHours(3);
        int id;

        await using (var db = PostgresFixture.CreateContext(connectionString))
        {
            var host = await AddUserAsync(db, "host");
            var ev = new Event { HostId = host.Id, Title = "Meetup", StartTimeUtc = start, EndTimeUtc = end };
            db.Events.Add(ev);
            await db.SaveChangesAsync();
            id = ev.Id;
        }

        await using (var db = PostgresFixture.CreateContext(connectionString))
        {
            var loaded = await db.Events.SingleAsync(e => e.Id == id);
            Assert.Equal(start, loaded.StartTimeUtc);
            Assert.Equal(end, loaded.EndTimeUtc);
            Assert.Equal(DateTimeKind.Utc, loaded.StartTimeUtc!.Value.Kind);
        }
    }

    // Npgsql refuses local times for timestamptz columns. This pins down why
    // every DateTime the app stores must be converted with ToUniversalTime() first.
    [Fact]
    public async Task Saving_a_local_time_is_rejected()
    {
        var connectionString = await postgres.CreateMigratedDatabaseAsync();
        await using var db = PostgresFixture.CreateContext(connectionString);
        var host = await AddUserAsync(db, "host");

        db.Events.Add(new Event { HostId = host.Id, StartTimeUtc = DateTime.Now });

        var error = await Assert.ThrowsAnyAsync<Exception>(() => db.SaveChangesAsync());
        Assert.Contains("Kind=Local", error.ToString());
    }

    [Fact]
    public async Task Rsvp_status_and_composite_key_round_trip()
    {
        var connectionString = await postgres.CreateMigratedDatabaseAsync();
        int eventId;
        string userId;

        await using (var db = PostgresFixture.CreateContext(connectionString))
        {
            var host = await AddUserAsync(db, "host");
            var ev = new Event { HostId = host.Id, Title = "Meetup" };
            db.Events.Add(ev);
            await db.SaveChangesAsync();
            db.EventRsvps.Add(new EventRsvp { EventId = ev.Id, UserId = host.Id, Status = RsvpStatus.Waitlisted });
            await db.SaveChangesAsync();
            (eventId, userId) = (ev.Id, host.Id);
        }

        await using (var db = PostgresFixture.CreateContext(connectionString))
        {
            var rsvp = await db.EventRsvps.SingleAsync();
            Assert.Equal((eventId, userId, RsvpStatus.Waitlisted), (rsvp.EventId, rsvp.UserId, rsvp.Status));
        }
    }

    // Event.Host is DeleteBehavior.Restrict: the database must refuse to delete
    // a user who still hosts events, rather than silently deleting the events.
    [Fact]
    public async Task Deleting_a_user_who_hosts_an_event_is_refused()
    {
        var connectionString = await postgres.CreateMigratedDatabaseAsync();
        string hostId;

        await using (var db = PostgresFixture.CreateContext(connectionString))
        {
            var host = await AddUserAsync(db, "host");
            db.Events.Add(new Event { HostId = host.Id, Title = "Meetup" });
            await db.SaveChangesAsync();
            hostId = host.Id;
        }

        await using (var db = PostgresFixture.CreateContext(connectionString))
        {
            // Delete with SQL so the check is the database's foreign key, not EF's change tracker.
            await Assert.ThrowsAsync<Npgsql.PostgresException>(() =>
                db.Users.Where(u => u.Id == hostId).ExecuteDeleteAsync());
        }

        await using (var check = PostgresFixture.CreateContext(connectionString))
        {
            Assert.Equal(1, await check.Events.CountAsync());
        }
    }

    [Fact]
    public async Task Two_users_with_the_same_normalized_name_are_refused()
    {
        var connectionString = await postgres.CreateMigratedDatabaseAsync();
        await using var db = PostgresFixture.CreateContext(connectionString);
        await AddUserAsync(db, "fox");

        db.Users.Add(new ApplicationUser { UserName = "Fox", NormalizedUserName = "FOX" });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    private static async Task<ApplicationUser> AddUserAsync(Core.Data.AppDbContext db, string name)
    {
        var user = new ApplicationUser { UserName = name, NormalizedUserName = name.ToUpperInvariant() };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }
}
