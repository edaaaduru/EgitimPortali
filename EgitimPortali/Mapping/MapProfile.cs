using AutoMapper;
using EgitimPortali.Models;
using EgitimPortali.ViewModels;

namespace EgitimPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            // Identity kullanıcısı -> ViewModel (roller controller'da ayrıca doldurulur)
            CreateMap<AppUser, UserModel>()
                .ForMember(d => d.Roles, o => o.Ignore())
                .ForMember(d => d.NewPassword, o => o.Ignore());
            CreateMap<AppUser, ProfileModel>()
                .ForMember(d => d.Roles, o => o.Ignore());
            CreateMap<AppRole, RoleModel>()
                .ForMember(d => d.UserCount, o => o.Ignore());

            CreateMap<Category, CategoryModel>()
                .ForMember(d => d.CourseCount, o => o.MapFrom(s => s.Courses != null ? s.Courses.Count : 0));
            CreateMap<CategoryModel, Category>()
                .ForMember(d => d.Courses, o => o.Ignore());

            CreateMap<Course, CourseModel>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : ""))
                .ForMember(d => d.InstructorName, o => o.MapFrom(s => s.Instructor != null ? s.Instructor.FullName : ""))
                .ForMember(d => d.InstructorPhotoUrl, o => o.MapFrom(s => s.Instructor != null ? s.Instructor.PhotoUrl : "no-img.png"))
                .ForMember(d => d.LessonCount, o => o.MapFrom(s => s.Lessons != null ? s.Lessons.Count(l => l.IsActive) : 0))
                .ForMember(d => d.TotalMinutes, o => o.MapFrom(s => s.Lessons != null ? s.Lessons.Where(l => l.IsActive).Sum(l => l.DurationMinutes) : 0))
                .ForMember(d => d.StudentCount, o => o.MapFrom(s => s.Enrollments != null ? s.Enrollments.Count : 0))
                .ForMember(d => d.ReviewCount, o => o.MapFrom(s => s.Reviews != null ? s.Reviews.Count(r => r.IsActive) : 0))
                .ForMember(d => d.AverageRating, o => o.MapFrom(s => s.Reviews != null && s.Reviews.Any(r => r.IsActive)
                    ? Math.Round(s.Reviews.Where(r => r.IsActive).Average(r => r.Rating), 1) : 0))
                .ForMember(d => d.PhotoFile, o => o.Ignore());

            CreateMap<Lesson, LessonModel>()
                .ForMember(d => d.CourseTitle, o => o.MapFrom(s => s.Course != null ? s.Course.Title : ""));
            CreateMap<LessonModel, Lesson>()
                .ForMember(d => d.Course, o => o.Ignore())
                .ForMember(d => d.Progresses, o => o.Ignore());

            CreateMap<Review, ReviewModel>()
                .ForMember(d => d.UserFullName, o => o.MapFrom(s => s.User != null ? s.User.FullName : ""))
                .ForMember(d => d.UserPhotoUrl, o => o.MapFrom(s => s.User != null ? s.User.PhotoUrl : "no-img.png"))
                .ForMember(d => d.CourseTitle, o => o.MapFrom(s => s.Course != null ? s.Course.Title : ""));

            CreateMap<Announcement, AnnouncementModel>().ReverseMap();
            CreateMap<ContactMessage, ContactMessageModel>().ReverseMap();
        }
    }
}
