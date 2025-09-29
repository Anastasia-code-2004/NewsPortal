namespace NewsPortal.Web.Services.FileService
{
    public interface IFileService
    {
        Task<FileSaveResult> SaveImageAsync(IFormFile file);
        void DeleteImage(string imagePath);
    }
}
