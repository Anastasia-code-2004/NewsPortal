namespace NewsPortal.Domain.Entities
{
    public class News
    {
        public int Id { get; set; }
        public string TitleRu { get; set; } = null!;
        public string TitleEn { get; set; } = null!;
        public string SubtitleRu { get; set; } = null!;
        public string SubtitleEn { get; set; } = null!;
        public string TextRu { get; set; } = null!;
        public string TextEn { get; set; } = null!;
        public string ImagePath { get; set; } = null!;
        public DateTime DateTime { get; set; } = DateTime.UtcNow;
    }
}
