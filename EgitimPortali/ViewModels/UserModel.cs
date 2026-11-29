using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class UserModel : BaseModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta adresi giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Rol")]
        public string Role { get; set; }

        [Display(Name = "Fotoğraf")]
        public string PhotoUrl { get; set; }

        [Display(Name = "Hakkında")]
        public string Bio { get; set; }

        public string RoleName => Role switch
        {
            "Admin" => "Yönetici",
            "Egitmen" => "Eğitmen",
            _ => "Üye"
        };
    }
}
