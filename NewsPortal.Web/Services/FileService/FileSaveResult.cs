namespace NewsPortal.Web.Services.FileService
{
    public class FileSaveResult
    {
        public bool Success { get; set; }
        public string? FilePath { get; set; }
        public string? ErrorKey { get; set; } // ключ для локализации ошибки
    }
}
