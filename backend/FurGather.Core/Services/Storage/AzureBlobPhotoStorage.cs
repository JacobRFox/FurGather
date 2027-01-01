using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace FurGather.Core.Services.Storage;

public class AzureBlobPhotoStorage(BlobContainerClient _container) : IPhotoStorage{
    public async Task SaveAsync(string key, Stream content, string contentType, CancellationToken ct){
        var options = new BlobUploadOptions{
            HttpHeaders = new BlobHttpHeaders{
                ContentType = contentType
            }
        };
        await _container.GetBlobClient(key).UploadAsync(content, options, ct);
        
    }

    public async Task<Stream?> OpenAsync(string key, CancellationToken ct){
        try{
            var blobClient = _container.GetBlobClient(key);
            var response = await blobClient.DownloadAsync(ct);
            return response.Value.Content;
        }
        catch(RequestFailedException ex) when(ex.ErrorCode == BlobErrorCode.BlobNotFound){
            return null;
        }
    }

    public Task DeleteAsync(string key, CancellationToken ct){
        return _container.GetBlobClient(key).DeleteIfExistsAsync(cancellationToken: ct);
    }
}
