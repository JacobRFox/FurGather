using FurGather.Api.Models;
using FurGather.Api.Services.Storage;
using ImageMagick;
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

        MagickFormat? format = file.ContentType switch{
            "image/jpeg" => MagickFormat.Jpeg,
            "image/png" => MagickFormat.Png,
            "image/webp" => MagickFormat.WebP,
            _ => null
        };
        if(format is null){
            return BadRequest("Invalid file type. Only JPEG, PNG, and WebP are allowed.");
        }

        using var output = new MemoryStream();
        try{
            var settings = new MagickReadSettings{
                Format = format.Value
            };
            await using var input = file.OpenReadStream();

            var info = new MagickImageInfo(input);
            if(info.Width > 8000 || info.Height > 8000){
                return BadRequest("Image dimensions exceed the maximum allowed size of 8000x8000 pixels.");
            }
            input.Position = 0;

            using var image = new MagickImage(input, settings);
            image.AutoOrient();
            image.Resize(new MagickGeometry(512, 512){ FillArea = true });
            image.Crop(512, 512, Gravity.Center);
            image.ResetPage();
            image.Strip();
            image.Write(output, MagickFormat.WebP);
        }
        catch (MagickException){
            return BadRequest("Failed to process the image. Please ensure it is a valid image file.");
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
