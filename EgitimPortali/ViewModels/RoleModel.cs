using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    // Rol yönetimi formu ve listesi
    public class RoleModel
    {
        public int Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol Adı Giriniz!")]
        [StringLength(50)]
        [RegularExpression("^[a-zA-Z0-9]+$", ErrorMessage = "Rol adında boşluk ve Türkçe karakter kullanılamaz!")]
        public string Name { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(200)]
        public string Description { get; set; }

        public int UserCount { get; set; }

        // Sistem rolleri (Admin, Egitmen, Uye) kodda kullanıldığı için silinemez ve adı değiştirilemez
        public static readonly string[] SystemRoles = { "Admin", "Egitmen", "Uye" };
        public bool IsSystem => SystemRoles.Contains(Name);
    }

    // Kullanıcıya rol atama sayfası
    public class UserRolesModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string PhotoUrl { get; set; }
        public List<RoleCheckItem> Roles { get; set; } = new();
    }

    public class RoleCheckItem
    {
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsAssigned { get; set; }
    }
}
