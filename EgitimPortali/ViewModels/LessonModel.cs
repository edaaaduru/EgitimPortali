using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class LessonModel : BaseModel
    {
        [Display(Name = "Ders Adı")]
        [Required(ErrorMessage = "Ders Adı Giriniz!")]
        [StringLength(150)]
        public string Title { get; set; }

        [Display(Name = "İçerik")]
        [Required(ErrorMessage = "Ders İçeriği Giriniz!")]
        public string Content { get; set; }

        [Display(Name = "YouTube Video Bağlantısı")]
        public string VideoUrl { get; set; }

        [Display(Name = "Sıra No")]
        [Range(1, 1000, ErrorMessage = "Sıra numarası 1 veya daha büyük olmalıdır!")]
        public int OrderNo { get; set; }

        [Display(Name = "Süre (dakika)")]
        [Range(1, 1000, ErrorMessage = "Geçerli bir süre giriniz!")]
        public int DurationMinutes { get; set; }

        [Display(Name = "Önizleme Dersi (kayıtsız izlenebilir)")]
        public bool IsPreview { get; set; }

        public int CourseId { get; set; }
        public string CourseTitle { get; set; }

        public string EmbedUrl => Helpers.VideoHelper.ToEmbedUrl(VideoUrl);
    }
}
