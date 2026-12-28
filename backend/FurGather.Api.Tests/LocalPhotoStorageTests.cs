using System.Text;
using FurGather.Api.Services.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace FurGather.Api.Tests;

public sealed class LocalPhotoStorageTests : IDisposable
{
    private const string Key = "events/1/abc/large.webp";
    private readonly string _contentRoot = Directory.CreateTempSubdirectory("furgather-tests-").FullName;
    private readonly LocalPhotoStorage _storage;

    public LocalPhotoStorageTests() => _storage = CreateStorage(_contentRoot);

    public void Dispose() => Directory.Delete(_contentRoot, recursive: true);

    [Fact]
    public async Task Save_then_open_returns_the_same_content()
    {
        await SaveAsync(_storage, "photo");

        Assert.Equal("photo", await ReadAsync(_storage));
    }

    [Fact]
    public async Task Save_writes_under_the_uploads_folder()
    {
        await SaveAsync(_storage, "photo");

        Assert.True(File.Exists(Path.Combine(_contentRoot, "uploads", "events", "1", "abc", "large.webp")));
    }

    [Fact]
    public async Task Save_replaces_all_of_the_existing_content()
    {
        await SaveAsync(_storage, "a much longer original");
        await SaveAsync(_storage, "new");

        Assert.Equal("new", await ReadAsync(_storage));
    }

    [Fact]
    public async Task Open_returns_null_when_the_photo_does_not_exist()
    {
        Assert.Null(await _storage.OpenAsync(Key, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_removes_the_photo()
    {
        await SaveAsync(_storage, "photo");

        await _storage.DeleteAsync(Key, CancellationToken.None);

        Assert.Null(await _storage.OpenAsync(Key, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_does_nothing_when_the_photo_does_not_exist()
    {
        await _storage.DeleteAsync(Key, CancellationToken.None);
    }

    [Theory]
    [InlineData("../app.db")]
    [InlineData("events/../../app.db")]
    [InlineData("../uploads-other/photo.webp")] // sibling folder sharing the "uploads" prefix
    [InlineData("/etc/passwd")]
    [InlineData("")]
    public async Task Keys_outside_the_uploads_folder_are_rejected(string key)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _storage.SaveAsync(key, new MemoryStream(), "image/webp", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => _storage.OpenAsync(key, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => _storage.DeleteAsync(key, CancellationToken.None));
    }

    [Fact]
    public async Task Failed_save_keeps_the_existing_photo()
    {
        await SaveAsync(_storage, "original");

        await Assert.ThrowsAsync<IOException>(
            () => _storage.SaveAsync(Key, new FailingStream(), "image/webp", CancellationToken.None));

        Assert.Equal("original", await ReadAsync(_storage));
    }

    [Fact]
    public async Task Content_root_does_not_have_to_be_normalized()
    {
        var storage = CreateStorage(Path.Combine(_contentRoot, "sub", ".."));

        await SaveAsync(storage, "photo");

        Assert.Equal("photo", await ReadAsync(storage));
    }

    private static LocalPhotoStorage CreateStorage(string contentRoot) =>
        new(new FakeEnvironment { ContentRootPath = contentRoot });

    private static Task SaveAsync(LocalPhotoStorage storage, string content) =>
        storage.SaveAsync(Key, new MemoryStream(Encoding.UTF8.GetBytes(content)), "image/webp", CancellationToken.None);

    private static async Task<string> ReadAsync(LocalPhotoStorage storage)
    {
        await using var stream = await storage.OpenAsync(Key, CancellationToken.None);
        Assert.NotNull(stream);
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }

    // Simulates a client disconnecting before the upload finishes
    private sealed class FailingStream : MemoryStream
    {
        public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken ct) =>
            throw new IOException("Upload interrupted");
    }

    private sealed class FakeEnvironment : IWebHostEnvironment
    {
        public string ContentRootPath { get; set; } = "";
        public string WebRootPath { get; set; } = "";
        public string ApplicationName { get; set; } = "FurGather.Api.Tests";
        public string EnvironmentName { get; set; } = "Development";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}
