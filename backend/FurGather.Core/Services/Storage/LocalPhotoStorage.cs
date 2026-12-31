
namespace FurGather.Core.Services.Storage;


public class LocalPhotoStorage(string rootPath) : IPhotoStorage{
    private readonly string _root = Path.GetFullPath(rootPath);

    public async Task SaveAsync(string key, Stream content, string contentType, CancellationToken ct){
        var path = Resolve(key);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var filestream = File.Create(path);
        await content.CopyToAsync(filestream, ct);
    }

    public Task<Stream?> OpenAsync(string key, CancellationToken ct){
        var path = Resolve(key);
        return Task.FromResult<Stream?>(File.Exists(path) ? File.OpenRead(path) : null); 
    }

    public Task DeleteAsync(string key, CancellationToken ct){
        var path = Resolve(key);
        if(File.Exists(path)){
            File.Delete(path);
        }
        return Task.CompletedTask;
    }

    public string Resolve(string key){
        var path = Path.GetFullPath(Path.Combine(_root, key));
        return path.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal) ?
            path : throw new ArgumentException("Invalid key", nameof(key));
    }
}
