using System.ComponentModel.DataAnnotations;

namespace NewsPortal.Web.Models
{
    public class NewsEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Required")]
        [StringLength(200, ErrorMessage = "Max200")]
        public string TitleRu { get; set; } = null!;

        [Required(ErrorMessage = "Required")]
        [StringLength(200, ErrorMessage = "Max200")]
        public string TitleEn { get; set; } = null!;

        [Required(ErrorMessage = "Required")]
        [StringLength(200, ErrorMessage = "Max200")]
        public string SubtitleRu { get; set; } = null!;

        [Required(ErrorMessage = "Required")]
        [StringLength(200, ErrorMessage = "Max200")]
        public string SubtitleEn { get; set; } = null!;

        [Required(ErrorMessage = "Required")]
        [StringLength(1000, ErrorMessage = "Max1000")]
        public string TextRu { get; set; } = null!;

        [Required(ErrorMessage = "Required")]
        [StringLength(1000, ErrorMessage = "Max1000")]
        public string TextEn { get; set; } = null!;

        public IFormFile? Image { get; set; }

        public string? ExistingImagePath { get; set; }
    }
}