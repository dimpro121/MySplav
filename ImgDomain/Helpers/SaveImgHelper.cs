using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ImgDomain.Helpers
{
    internal static class SaveImgHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

        internal static async Task<string> SaveImgAsync(Stream content, string originalFileName, string directory)
        {
            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException("Недопустимый формат изображения");
            }

            Directory.CreateDirectory(directory);

            var fileName = $"{Guid.NewGuid()}{extension}";
            await using var file = File.Create(Path.Combine(directory, fileName));
            await content.CopyToAsync(file);

            return fileName;
        }
    }
}
