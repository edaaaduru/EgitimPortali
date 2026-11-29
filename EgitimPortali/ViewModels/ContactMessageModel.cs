using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class ContactMessageModel : BaseModel
    {
        [Display(Name = "Adınız Soyadınız")]
        [Required(ErrorMessage = "Adınızı Soyadınızı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta adresi giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Konu")]
        [Required(ErrorMessage = "Konu Giriniz!")]
        public string Subject { get; set; }

        [Display(Name = "Mesajınız")]
        [Required(ErrorMessage = "Mesaj Giriniz!")]
        [StringLength(2000)]
        public string Message { get; set; }

        public bool IsRead { get; set; }
    }
}
