using Microsoft.AspNetCore.Identity;

namespace EgitimPortali.Models
{
    // ASP.NET Identity kullanıcısı (AspNetUsers tablosu)
    // UserName, Email, PasswordHash gibi alanlar IdentityUser'dan gelir
    public class AppUser : IdentityUser<int>
    {
        public string FullName { get; set; }
        public string PhotoUrl { get; set; }
        public string Bio { get; set; }           // Eğitmen profil yazısı
        public bool IsActive { get; set; }        // Pasif kullanıcı giriş yapamaz
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }

        public ICollection<Course> Courses { get; set; }          // Eğitmenin verdiği kurslar
        public ICollection<Enrollment> Enrollments { get; set; }  // Kayıt olduğu kurslar
        public ICollection<Review> Reviews { get; set; }
    }
}
