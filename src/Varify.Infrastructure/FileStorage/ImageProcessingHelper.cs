using SkiaSharp;

namespace Varify.Infrastructure.FileStorage;

public static class ImageProcessingHelper
{
    private const int MaxDimension = 1920;
    private const int JpegQuality = 82;
    private const int WebpQuality = 82;

    public static Task<MemoryStream> ResizeAndCompressAsync(Stream inputStream, string extension)
    {
        using var original = SKBitmap.Decode(inputStream);

        if (original is null)
        {
            throw new InvalidOperationException("Görsel çözümlenemedi.");
        }

        var bitmap = original;
        SKBitmap? resized = null;

        if (original.Width > MaxDimension || original.Height > MaxDimension)
        {
            var scale = Math.Min(
                (float)MaxDimension / original.Width,
                (float)MaxDimension / original.Height);

            var newWidth = Math.Max(1, (int)(original.Width * scale));
            var newHeight = Math.Max(1, (int)(original.Height * scale));

            resized = original.Resize(
                new SKImageInfo(newWidth, newHeight, original.ColorType, original.AlphaType),
                new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));

            if (resized is not null)
            {
                bitmap = resized;
            }
        }

        using var _ = resized;
        using var image = SKImage.FromBitmap(bitmap);

        var format = extension.ToLowerInvariant() switch
        {
            ".png" => SKEncodedImageFormat.Png,
            ".webp" => SKEncodedImageFormat.Webp,
            _ => SKEncodedImageFormat.Jpeg
        };

        var quality = format == SKEncodedImageFormat.Webp ? WebpQuality : JpegQuality;

        using var data = image.Encode(format, quality);

        var outputStream = new MemoryStream();
        data.SaveTo(outputStream);
        outputStream.Position = 0;

        return Task.FromResult(outputStream);
    }
}
