namespace EgitimPortali.Models
{
    public class User : BaseEntity
    {
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }          // Admin, Egitmen, Uye
        public string PhotoUrl { get; set; }
        public string Bio { get; set; }           // Eğitmen profil yazısı

        public ICollection<Course> Courses { get; set; }          // Eğitmenin verdiği kurslar
        public ICollection<Enrollment> Enrollments { get; set; }  // Kayıt olduğu kurslar
        public ICollection<Review> Reviews { get; set; }
    }
}
