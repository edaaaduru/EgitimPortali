using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class RegisterModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter girilebilir!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter olmalıdır!")]
        [RegularExpression("^[a-zA-Z0-9._-]+$", ErrorMessage = "Kullanıcı adında Türkçe karakter ve boşluk kullanılamaz!")]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta adresi giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d).+$", ErrorMessage = "Parola en az bir büyük harf, bir küçük harf ve bir rakam içermelidir!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Parola Tekrar")]
        [Required(ErrorMessage = "Parola Tekrar Giriniz!")]
        [Compare("Password", ErrorMessage = "Parolalar uyuşmuyor!")]
        [DataType(DataType.Password)]
        public string PasswordConfirm { get; set; }

        [Display(Name = "Fotoğraf")]
        public IFormFile PhotoFile { get; set; }

        // Sadece yönetici panelinden kullanıcı eklerken kullanılır
        [Display(Name = "Rol")]
        public string Role { get; set; }
    }
}
