namespace EgitimPortali.Models
{
    // Kullanıcı - Kurs kaydı (Created alanı kayıt tarihidir)
    public class Enrollment : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public bool IsCompleted { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}
