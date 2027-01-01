using FurGather.Core.Data;
using FurGather.Core.Models;
using FurGather.Core.Services.Images;
using FurGather.Core.Services.Storage;
using Microsoft.EntityFrameworkCore;

namespace FurGather.Core.Services;

public class EventPhotoService(AppDbContext _dbContext, IPhotoStorage _photoStorage){

    public async Task<IEnumerable<EventPhoto>> GetEventPhotosByEventIdAsync(int eventId){
        return await _dbContext.EventPhotos
            .Where(ep => ep.EventId == eventId)
            .ToListAsync();
    }
    
    public async Task AddEventPhotoAsync(EventPhoto eventPhoto, Stream photo, string contentType, CancellationToken cancellationToken = default){
        MemoryStream imageData = new MemoryStream();
        MemoryStream thumbnailData = new MemoryStream();

        GalleryImage.Process(photo, contentType, imageData, thumbnailData);
        
        Guid photoGuid = Guid.NewGuid();
        
        string fullKey = $"/event-photos/{eventPhoto.EventId}/full/{photoGuid}.webp";
        string thumbKey = $"/event-photos/{eventPhoto.EventId}/thumb/{photoGuid}.webp";

        await _photoStorage.SaveAsync(fullKey, imageData, "image/webp", cancellationToken); 
        await _photoStorage.SaveAsync(thumbKey, thumbnailData, "image/webp", cancellationToken);
        
        _dbContext.EventPhotos.Add(eventPhoto);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
} 



