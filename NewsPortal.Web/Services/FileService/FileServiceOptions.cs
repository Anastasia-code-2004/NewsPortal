namespace NewsPortal.Web.Services.FileService
{
    public class FileServiceOptions
    {
        public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".webp"];
        public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;
        public string UploadFolder { get; set; } = "images";
    }
}