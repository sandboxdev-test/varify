using SkiaSharp;
using Varify.Infrastructure.FileStorage;

namespace Varify.UnitTests.FileStorage;

public class ImageProcessingHelperTests
{
    private static MemoryStream CreateTestImage(int width, int height)
    {
        using var bitmap = new SKBitmap(width, height);

        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.CornflowerBlue);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        var stream = new MemoryStream();
        data.SaveTo(stream);
        stream.Position = 0;

        return stream;
    }

    [Fact]
    public async Task ResizeAndCompressAsync_DownscalesImageLargerThanMaxDimension()
    {
        using var input = CreateTestImage(3000, 2000);

        var output = await ImageProcessingHelper.ResizeAndCompressAsync(input, ".jpg");

        using var resultBitmap = SKBitmap.Decode(output);

        Assert.True(resultBitmap.Width <= 1920);
        Assert.True(resultBitmap.Height <= 1920);
        Assert.True(resultBitmap.Width > resultBitmap.Height * 0.5);
    }

    [Fact]
    public async Task ResizeAndCompressAsync_LeavesSmallImageDimensionsUnchanged()
    {
        using var input = CreateTestImage(400, 300);

        var output = await ImageProcessingHelper.ResizeAndCompressAsync(input, ".png");

        using var resultBitmap = SKBitmap.Decode(output);

        Assert.Equal(400, resultBitmap.Width);
        Assert.Equal(300, resultBitmap.Height);
    }
}
