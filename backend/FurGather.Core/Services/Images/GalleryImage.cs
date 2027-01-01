using ImageMagick;

namespace FurGather.Core.Services.Images;

public static class GalleryImage
{
    public static void Process(Stream input, string contentType, Stream fullOutput, Stream thumbnailOutput){
        MagickFormat format = contentType switch {
            "image/jpeg" => MagickFormat.Jpeg,
            "image/png" => MagickFormat.Png,
            "image/webp" => MagickFormat.WebP,
            _ => throw new NotSupportedException($"Content type {contentType} is not supported.")
        };

        try{
            var settings = new MagickReadSettings { Format = format };

            var info = new MagickImageInfo(input);
            if(info.Width > 8000 || info.Height > 8000){
                throw new InvalidOperationException("Image dimensions exceed the maximum allowed size of 8000x8000 pixels.");
            }
            input.Position = 0; 

            using var image = new MagickImage(input, settings);
            image.AutoOrient();
            image.ResetPage();
            image.Strip();
            image.Write(fullOutput, MagickFormat.WebP);

            image.Resize(new MagickGeometry(512, 512) { IgnoreAspectRatio = false });
            image.Write(thumbnailOutput, MagickFormat.WebP);
        } catch (MagickException ex){
            throw new InvalidOperationException("Failed to process the image.", ex);
        }
    } 
}
