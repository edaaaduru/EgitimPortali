using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class CourseModel : BaseModel
    {
        [Display(Name = "Kurs Adı")]
        [Required(ErrorMessage = "Kurs Adı Giriniz!")]
        [StringLength(150)]
        public string Title { get; set; }

        [Display(Name = "Kısa Açıklama")]
        [Required(ErrorMessage = "Kısa Açıklama Giriniz!")]
        [StringLength(250)]
        public string ShortDescription { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama Giriniz!")]
        public string Description { get; set; }

        [Display(Name = "Görsel")]
        public string ImageUrl { get; set; }

        [Display(Name = "Seviye")]
        [Required(ErrorMessage = "Seviye Seçiniz!")]
        public string Level { get; set; }

        [Display(Name = "Fiyat (0 = Ücretsiz)")]
        [Range(0, 100000, ErrorMessage = "Geçerli bir fiyat giriniz!")]
        public decimal Price { get; set; }

        [Display(Name = "Öne Çıkan")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Kategori")]
        [Range(1, int.MaxValue, ErrorMessage = "Kategori Seçiniz!")]
        public int CategoryId { get; set; }

        [Display(Name = "Eğitmen")]
        public int InstructorId { get; set; }

        [Display(Name = "Kurs Görseli")]
        public IFormFile PhotoFile { get; set; }

        // Listelemede kullanılan ek bilgiler
        public string CategoryName { get; set; }
        public string InstructorName { get; set; }
        public string InstructorPhotoUrl { get; set; }
        public int LessonCount { get; set; }
        public int StudentCount { get; set; }
        public int TotalMinutes { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        public string PriceText => Price == 0 ? "Ücretsiz" : Price.ToString("N2") + " ₺";
    }
}
