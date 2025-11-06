using Application.Abstractions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace Infrastructure.Services;

public class ImageProcessor : IImageProcessor
{
    public async Task<(string path, int width, int height)> ConvertToJpegAsync(string inputPath, int w, int h, CancellationToken ct)
    {
        using var img = await Image.LoadAsync(inputPath, ct);
        img.Mutate(x => x.Resize(new ResizeOptions{ Size = new Size(w, h), Mode = ResizeMode.Max }));
        var outPath = Path.ChangeExtension(inputPath, ".jpg");
        await img.SaveAsJpegAsync(outPath, new JpegEncoder { Quality = 85 }, ct);
        return (outPath, img.Width, img.Height);
    }
}
