using ImageMagick;

namespace FurGather.Core.Services.Images;

public static class AvatarImage{
    // Writes a 512x512 WebP with metadata removed. Input must be seekable.
    public static void Process(Stream input, string contentType, Stream output){
        MagickFormat format = contentType switch{
            "image/jpeg" => MagickFormat.Jpeg,
            "image/png" => MagickFormat.Png,
            "image/webp" => MagickFormat.WebP,
            _ => throw new InvalidImageException("Invalid file type. Only JPEG, PNG, and WebP are allowed.")
        };

        try{
            var settings = new MagickReadSettings{ Format = format };

            var info = new MagickImageInfo(input);
            if(info.Width > 8000 || info.Height > 8000){
                throw new InvalidImageException("Image dimensions exceed the maximum allowed size of 8000x8000 pixels.");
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
        catch (MagickException ex){
            throw new InvalidImageException("Failed to process the image. Please ensure it is a valid image file.", ex);
        }
    }
}
