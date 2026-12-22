namespace EgitimPortali.Models
{
    public class Course : BaseEntity
    {
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Level { get; set; }       // Başlangıç, Orta, İleri
        public decimal Price { get; set; }      // 0 = Ücretsiz
        public bool IsFeatured { get; set; }    // Ana sayfada öne çıkan

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int InstructorId { get; set; }
        public AppUser Instructor { get; set; }

        public ICollection<Lesson> Lessons { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}
