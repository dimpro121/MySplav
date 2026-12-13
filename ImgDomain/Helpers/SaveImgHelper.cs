using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ImgDomain.Helpers
{
    internal static class SaveImgHelper
    {
        private const int PreviewWidth = 250;
        private const int JpegQuality = 90;

        private static readonly Dictionary<string, SKEncodedImageFormat> Formats = new()
        {
            [".jpg"] = SKEncodedImageFormat.Jpeg,
            [".jpeg"] = SKEncodedImageFormat.Jpeg,
            [".png"] = SKEncodedImageFormat.Png
        };

        internal static async Task<string> SaveImgAsync(Stream content, string originalFileName, string directory)
        {
            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            if (!Formats.TryGetValue(extension, out var format))
            {
                throw new InvalidOperationException("Недопустимый формат изображения");
            }

            using var buffer = new MemoryStream();
            await content.CopyToAsync(buffer);
            var bytes = buffer.ToArray();

            using var source = SKBitmap.Decode(bytes) ?? throw new InvalidOperationException("Файл не является изображением");

            Directory.CreateDirectory(directory);

            var id = Guid.NewGuid();
            var fullFileName = $"{id}_full{extension}";
            var previewFileName = $"{id}{extension}";

            await File.WriteAllBytesAsync(Path.Combine(directory, fullFileName), bytes);

            using var preview = ResizeToWidth(source, PreviewWidth);
            using var image = SKImage.FromBitmap(preview);
            using var encoded = image.Encode(format, JpegQuality);
            await using var output = File.Create(Path.Combine(directory, previewFileName));
            encoded.SaveTo(output);

            return previewFileName;
        }

        private static SKBitmap ResizeToWidth(SKBitmap source, int width)
        {
            var targetWidth = Math.Min(width, source.Width);
            var targetHeight = source.Height * targetWidth / source.Width;

            return source.Resize(new SKImageInfo(targetWidth, targetHeight), new SKSamplingOptions(SKCubicResampler.Mitchell));
        }
    }
}
