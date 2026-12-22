namespace EgitimPortali.ViewModels
{
    // Ana sayfa
    public class HomeIndexModel
    {
        public List<CourseModel> FeaturedCourses { get; set; } = new();
        public List<CategoryModel> Categories { get; set; } = new();
        public List<AnnouncementModel> Announcements { get; set; } = new();
        public int CourseCount { get; set; }
        public int StudentCount { get; set; }
        public int InstructorCount { get; set; }
        public int LessonCount { get; set; }
    }

    // Kurs kataloğu (arama, filtre, sayfalama)
    public class CatalogModel
    {
        public List<CourseModel> Courses { get; set; } = new();
        public List<CategoryModel> Categories { get; set; } = new();
        public int? CategoryId { get; set; }
        public string Query { get; set; }
        public string Level { get; set; }
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
    }

    // Kurs detay sayfası
    public class CourseDetailModel
    {
        public CourseModel Course { get; set; }
        public UserModel Instructor { get; set; }
        public List<LessonModel> Lessons { get; set; } = new();
        public List<ReviewModel> Reviews { get; set; } = new();
        public List<CourseStudentModel> Students { get; set; } = new();   // kursu alanlar
        public int[] RatingCounts { get; set; } = new int[6];   // index = yıldız sayısı
        public bool IsEnrolled { get; set; }
        public int ProgressPercent { get; set; }
        public bool HasReviewed { get; set; }
        public ReviewModel NewReview { get; set; } = new() { Rating = 5 };
    }

    // Kurs detayında "Bu Kursu Alanlar" listesindeki bir öğrenci
    public class CourseStudentModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string PhotoUrl { get; set; }
        public DateTime EnrolledDate { get; set; }
        public bool IsCompleted { get; set; }
        public int ProgressPercent { get; set; }
        public bool HasReviewed { get; set; }

        // Yönetim panelindeki "Kursu Alanlar" sayfası için öğrencinin yorumu
        public int? Rating { get; set; }
        public string Comment { get; set; }
        public bool ReviewApproved { get; set; }
    }

    // Ders izleme sayfası
    public class WatchModel
    {
        public CourseModel Course { get; set; }
        public List<LessonModel> Lessons { get; set; } = new();
        public LessonModel CurrentLesson { get; set; }
        public List<int> CompletedLessonIds { get; set; } = new();
        public int ProgressPercent { get; set; }
        public bool IsCourseCompleted { get; set; }
        public int? PrevLessonId { get; set; }
        public int? NextLessonId { get; set; }
    }

    // Kurslarım sayfası
    public class MyCourseModel
    {
        public CourseModel Course { get; set; }
        public int ProgressPercent { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime EnrollDate { get; set; }
    }

    // Sertifika
    public class CertificateModel
    {
        public string FullName { get; set; }
        public string CourseTitle { get; set; }
        public string InstructorName { get; set; }
        public DateTime CompletedDate { get; set; }
        public int TotalMinutes { get; set; }
        public string CertificateNo { get; set; }
    }

    // Eğitmen profil sayfası
    public class InstructorProfileModel
    {
        public UserModel Instructor { get; set; }
        public List<CourseModel> Courses { get; set; } = new();
        public int StudentCount { get; set; }
        public double AverageRating { get; set; }
    }

    // Yönetim paneli ana sayfa
    public class DashboardModel
    {
        public int UserCount { get; set; }
        public int CourseCount { get; set; }
        public int EnrollmentCount { get; set; }
        public int UnreadMessageCount { get; set; }
        public int PendingReviewCount { get; set; }
        public int CompletedCount { get; set; }
        public int CategoryCount { get; set; }
        public List<string> CategoryNames { get; set; } = new();
        public List<int> CategoryCourseCounts { get; set; } = new();
        public List<string> MonthNames { get; set; } = new();
        public List<int> MonthlyEnrollments { get; set; } = new();
        public List<EnrollmentRow> LastEnrollments { get; set; } = new();
        public List<CourseModel> PopularCourses { get; set; } = new();
    }

    public class EnrollmentRow
    {
        public string UserFullName { get; set; }
        public string CourseTitle { get; set; }
        public DateTime Date { get; set; }
        public bool IsCompleted { get; set; }
    }
}
