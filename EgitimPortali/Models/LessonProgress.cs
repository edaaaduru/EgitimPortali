namespace EgitimPortali.Models
{
    // Kullanıcının tamamladığı dersler
    public class LessonProgress : BaseEntity
    {
        public int UserId { get; set; }
        public AppUser User { get; set; }

        public int LessonId { get; set; }
        public Lesson Lesson { get; set; }
    }
}
