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

        // Kullanıcının rolleri (Identity: AspNetUserRoles)
        [Display(Name = "Roller")]
        public List<string> Roles { get; set; } = new();

        [Display(Name = "Fotoğraf")]
        public string PhotoUrl { get; set; }

        [Display(Name = "Hakkında")]
        public string Bio { get; set; }

        [Display(Name = "Yeni Parola")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }   // Yönetici düzenlerken; boş bırakılırsa değişmez

        public bool IsLockedOut { get; set; }      // Hatalı girişler yüzünden kilitli mi?

        public string Role => Roles.Contains("Admin") ? "Admin" : Roles.Contains("Egitmen") ? "Egitmen" : "Uye";

        public string RoleName => Roles.Any()
            ? string.Join(", ", Roles.Select(Helpers.AuthHelper.RoleText))
            : "Rol yok";
    }
}
