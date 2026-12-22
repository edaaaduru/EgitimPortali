namespace EgitimPortali.Models
{
    // Kurs yorumu ve puanı (IsActive = yönetici onayı)
    public class Review : BaseEntity
    {
        public string Comment { get; set; }
        public int Rating { get; set; }   // 1 - 5

        public int UserId { get; set; }
        public AppUser User { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}
