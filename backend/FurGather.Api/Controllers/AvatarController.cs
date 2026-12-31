using FurGather.Core.Models;
using FurGather.Core.Services.Images;
using FurGather.Core.Services.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FurGather.Api.Controllers;

[ApiController, Authorize, Route("api/avatars")]
public class AvatarController(UserManager<ApplicationUser> users, IPhotoStorage storage) : ControllerBase{
    private const string UrlPrefix = "/api/avatars/";
    private static string Key(string guid) => $"avatars/{guid}.webp";

    [HttpPost]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken cancellationToken){
        var user = await users.GetUserAsync(User);
        if (user is null) return NotFound();

        await using var input = file.OpenReadStream();
        using var output = new MemoryStream();
        try{
            AvatarImage.Process(input, file.ContentType, output);
        }
        catch (InvalidImageException ex){
            return BadRequest(ex.Message);
        }

        var guid = Guid.NewGuid();
        output.Position = 0;
        await storage.SaveAsync(Key(guid.ToString()), output, "image/webp", cancellationToken);
        
        var oldUrl = user.ProfilePictureUrl;
        user.ProfilePictureUrl = UrlPrefix + guid;
        var result = await users.UpdateAsync(user);
        if(!result.Succeeded){
            await storage.DeleteAsync(Key(guid.ToString()), CancellationToken.None);
            return BadRequest(result.Errors);
        }

        if(oldUrl?.StartsWith(UrlPrefix) == true && Guid.TryParse(oldUrl[UrlPrefix.Length..], out var oldId)){
            await storage.DeleteAsync(Key(oldId.ToString()), CancellationToken.None);
        }

        return Ok( new { user.ProfilePictureUrl });
    }

    [HttpGet("{guid:guid}"), AllowAnonymous]
    public async Task<IActionResult> Get(Guid guid, CancellationToken cancellationToken){
        var stream = await storage.OpenAsync(Key(guid.ToString()), cancellationToken);
        if(stream is null) return NotFound();
        return File(stream, "image/webp"); 
    }
}
