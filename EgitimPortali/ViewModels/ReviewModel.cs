using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class ReviewModel : BaseModel
    {
        [Display(Name = "Yorumunuz")]
        [Required(ErrorMessage = "Yorum Giriniz!")]
        [StringLength(1000)]
        public string Comment { get; set; }

        [Display(Name = "Puan")]
        [Range(1, 5, ErrorMessage = "1 ile 5 arasında puan veriniz!")]
        public int Rating { get; set; }

        public int CourseId { get; set; }
        public int UserId { get; set; }

        public string UserFullName { get; set; }
        public string UserPhotoUrl { get; set; }
        public string CourseTitle { get; set; }
    }
}
