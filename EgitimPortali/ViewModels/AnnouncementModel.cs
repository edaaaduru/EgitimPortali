using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class AnnouncementModel : BaseModel
    {
        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık Giriniz!")]
        [StringLength(150)]
        public string Title { get; set; }

        [Display(Name = "İçerik")]
        [Required(ErrorMessage = "İçerik Giriniz!")]
        public string Content { get; set; }
    }
}
