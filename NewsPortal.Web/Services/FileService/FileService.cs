using Microsoft.Extensions.Options;

namespace NewsPortal.Web.Services.FileService
{
    public class FileService(IWebHostEnvironment env, IOptions<FileServiceOptions> options) : IFileService
    {
        private readonly IWebHostEnvironment _env = env;
        private readonly FileServiceOptions _options = options.Value;

        public async Task<FileSaveResult> SaveImageAsync(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_options.AllowedExtensions.Contains(ext))
                return new FileSaveResult { Success = false, ErrorKey = "InvalidExtension" };

            if (file.Length > _options.MaxFileSizeBytes)
                return new FileSaveResult { Success = false, ErrorKey = "FileTooLarge" };

            var imagesFolder = Path.Combine(_env.WebRootPath, _options.UploadFolder);
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(imagesFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return new FileSaveResult
            {
                Success = true,
                FilePath = $"/{_options.UploadFolder}/{fileName}"
            };
        }
        public void DeleteImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            var fileName = Path.GetFileName(imagePath);
            var fullPath = Path.Combine(_env.WebRootPath, "images", fileName);

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}