using System.Net;
using System.Net.Http.Json;
using FurGather.Core.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace FurGather.Api.Tests.Postgres;

// Starts the real API (Program.cs) against a real Postgres server, to check
// how it is wired up: the provider, MigrateOnStartup and data-protection keys.
[Collection("Postgres")]
[Trait("Category", "Integration")]
public sealed class AppDatabaseConfigurationTests(PostgresFixture postgres) : IDisposable
{
    private readonly string _tempDir = Directory.CreateTempSubdirectory("furgather-tests-").FullName;

    public void Dispose() => Directory.Delete(_tempDir, recursive: true);

    private string KeysPath => Path.Combine(_tempDir, "keys");

    private WebApplicationFactory<Program> CreateApp(string connectionString, bool migrateOnStartup) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("ConnectionStrings:Default", connectionString);
            web.UseSetting("MigrateOnStartup", migrateOnStartup.ToString());
            web.UseSetting("DataProtection:KeysPath", KeysPath);
            // Keep photo uploads local and out of Azure during tests.
            web.UseSetting("Storage:ConnectionString", "");
            web.UseSetting("Storage:Path", Path.Combine(_tempDir, "uploads"));
        });

    [Fact]
    public async Task App_uses_postgres_with_the_configured_connection_string()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using var app = CreateApp(connectionString, migrateOnStartup: false);

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Assert.True(db.Database.IsNpgsql());
        Assert.Equal(
            new NpgsqlConnectionStringBuilder(connectionString).Database,
            new NpgsqlConnectionStringBuilder(db.Database.GetConnectionString()).Database);
        Assert.True(await db.Database.CanConnectAsync());
    }

    [Fact]
    public async Task MigrateOnStartup_creates_the_schema_in_an_empty_database()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using var app = CreateApp(connectionString, migrateOnStartup: true);

        _ = app.Services; // builds and starts the app, which runs the startup code

        await using var db = PostgresFixture.CreateContext(connectionString);
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        Assert.Equal(0, await db.Events.CountAsync()); // table exists and is queryable
    }

    [Fact]
    public async Task Without_MigrateOnStartup_the_database_is_left_alone()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using var app = CreateApp(connectionString, migrateOnStartup: false);

        _ = app.Services;

        await using var db = PostgresFixture.CreateContext(connectionString);
        Assert.Empty(await db.Database.GetAppliedMigrationsAsync());
    }

    // End to end: Identity writes users to Postgres and issues a token encrypted
    // with data-protection keys, which must be saved to DataProtection:KeysPath.
    [Fact]
    public async Task A_user_can_register_and_log_in_and_keys_are_saved_to_the_configured_path()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        await using var app = CreateApp(connectionString, migrateOnStartup: true);
        var client = app.CreateClient();
        var credentials = new { email = "fox@example.com", password = "Passw0rd!" };

        var register = await client.PostAsJsonAsync("/api/auth/register", credentials);
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);

        var login = await client.PostAsJsonAsync("/api/auth/login", credentials);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var token = await login.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.False(string.IsNullOrEmpty(token?.AccessToken));

        await using (var db = PostgresFixture.CreateContext(connectionString))
        {
            var user = await db.Users.SingleAsync();
            Assert.Equal("fox@example.com", user.Email);
        }

        Assert.NotEmpty(Directory.GetFiles(KeysPath, "key-*.xml"));
    }

    // A token issued before a restart must still work after it, which is the
    // point of keeping the keys outside the container.
    [Fact]
    public async Task A_token_still_works_after_the_app_restarts()
    {
        var connectionString = await postgres.CreateDatabaseAsync();
        var credentials = new { email = "fox@example.com", password = "Passw0rd!" };
        string accessToken;

        await using (var first = CreateApp(connectionString, migrateOnStartup: true))
        {
            var client = first.CreateClient();
            (await client.PostAsJsonAsync("/api/auth/register", credentials)).EnsureSuccessStatusCode();
            var login = await client.PostAsJsonAsync("/api/auth/login", credentials);
            accessToken = (await login.Content.ReadFromJsonAsync<LoginResponse>())!.AccessToken;
        }

        await using var second = CreateApp(connectionString, migrateOnStartup: true);
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/manage/info");
        request.Headers.Authorization = new("Bearer", accessToken);

        var response = await second.CreateClient().SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private sealed record LoginResponse(string AccessToken);
}
