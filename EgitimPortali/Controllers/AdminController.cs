using EgitimPortali.Helpers;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    // Yönetim paneli ana sayfası (Dashboard)
    [Authorize(Roles = "Admin,Egitmen")]
    public class AdminController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly CourseRepository _courseRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly EnrollmentRepository _enrollmentRepository;
        private readonly ReviewRepository _reviewRepository;
        private readonly ContactMessageRepository _messageRepository;
        private readonly IMapper _mapper;

        public AdminController(UserRepository userRepository, CourseRepository courseRepository,
            CategoryRepository categoryRepository, EnrollmentRepository enrollmentRepository,
            ReviewRepository reviewRepository, ContactMessageRepository messageRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _courseRepository = courseRepository;
            _categoryRepository = categoryRepository;
            _enrollmentRepository = enrollmentRepository;
            _reviewRepository = reviewRepository;
            _messageRepository = messageRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            // Eğitmen sadece kendi kurslarının istatistiklerini görür
            int? instructorId = User.IsInRole("Admin") ? null : User.GetUserId();

            var coursesQuery = _courseRepository.GetWithDetails();
            if (instructorId.HasValue)
                coursesQuery = coursesQuery.Where(c => c.InstructorId == instructorId.Value);
            var courses = await coursesQuery.ToListAsync();
            var courseIds = courses.Select(c => c.Id).ToList();

            var enrollments = await _enrollmentRepository.Where(e => courseIds.Contains(e.CourseId)).ToListAsync();

            var model = new DashboardModel
            {
                UserCount = instructorId.HasValue
                    ? enrollments.Select(e => e.UserId).Distinct().Count()
                    : await _userRepository.CountAsync(),
                CourseCount = courses.Count,
                EnrollmentCount = enrollments.Count,
                CompletedCount = enrollments.Count(e => e.IsCompleted),
                UnreadMessageCount = await _messageRepository.CountAsync(m => !m.IsRead),
                PendingReviewCount = await _reviewRepository.CountAsync(r => !r.IsActive && courseIds.Contains(r.CourseId))
            };

            // Grafik 1: Kategorilere göre kurs sayısı
            var categories = await _categoryRepository.GetAllAsync();
            model.CategoryCount = categories.Count(c => c.IsActive);
            foreach (var category in categories)
            {
                model.CategoryNames.Add(category.Name);
                model.CategoryCourseCounts.Add(courses.Count(c => c.CategoryId == category.Id));
            }

            // Grafik 2: Son 6 ayın kayıt sayıları
            var culture = new System.Globalization.CultureInfo("tr-TR");
            for (int i = 5; i >= 0; i--)
            {
                var month = DateTime.Now.AddMonths(-i);
                model.MonthNames.Add(month.ToString("MMMM", culture));
                model.MonthlyEnrollments.Add(enrollments.Count(e => e.Created.Year == month.Year && e.Created.Month == month.Month));
            }

            // Son kayıtlar
            var last = await _enrollmentRepository.GetLastAsync(6, instructorId);
            model.LastEnrollments = last.Select(e => new EnrollmentRow
            {
                UserFullName = e.User.FullName,
                CourseTitle = e.Course.Title,
                Date = e.Created,
                IsCompleted = e.IsCompleted
            }).ToList();

            // En popüler kurslar
            model.PopularCourses = _mapper.Map<List<CourseModel>>(courses)
                .OrderByDescending(c => c.StudentCount).Take(5).ToList();

            return View(model);
        }
    }
}
