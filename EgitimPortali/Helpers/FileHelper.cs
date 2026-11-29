using Microsoft.Extensions.FileProviders;

namespace EgitimPortali.Helpers
{
    public static class FileHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" };

        public static bool IsImage(IFormFile file)
        {
            if (file == null) return false;
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            return AllowedExtensions.Contains(ext);
        }

        // Dosyayı wwwroot altındaki klasöre benzersiz isimle kaydeder, dosya adını döndürür
        public static async Task<string> SaveAsync(IFormFile file, IFileProvider fileProvider, string folderName)
        {
            var rootFolder = fileProvider.GetDirectoryContents("wwwroot");
            var folderPath = rootFolder.First(x => x.Name == folderName).PhysicalPath;
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName).ToLowerInvariant();
            var filePath = Path.Combine(folderPath, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }
    }
}
