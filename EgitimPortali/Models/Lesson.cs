namespace EgitimPortali.Models
{
    public class Lesson : BaseEntity
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string VideoUrl { get; set; }      // YouTube bağlantısı (isteğe bağlı)
        public int OrderNo { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsPreview { get; set; }       // Kayıt olmadan izlenebilir mi?

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public ICollection<LessonProgress> Progresses { get; set; }
    }
}
