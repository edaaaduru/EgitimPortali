using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class ProfileModel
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

        [Display(Name = "Hakkımda")]
        public string Bio { get; set; }

        public string PhotoUrl { get; set; }

        public string Roles { get; set; }   // Görüntüleme için: "Yönetici, Eğitmen"

        [Display(Name = "Yeni Fotoğraf")]
        public IFormFile PhotoFile { get; set; }
    }

    public class ChangePasswordModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut Parolanızı Giriniz!")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni Parola Giriniz!")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d).+$", ErrorMessage = "Parola en az bir büyük harf, bir küçük harf ve bir rakam içermelidir!")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Display(Name = "Yeni Parola Tekrar")]
        [Required(ErrorMessage = "Yeni Parola Tekrar Giriniz!")]
        [Compare("NewPassword", ErrorMessage = "Parolalar uyuşmuyor!")]
        [DataType(DataType.Password)]
        public string NewPasswordConfirm { get; set; }
    }
}
