using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    // Genel arayüz - Kurs listesi, kurs detayı ve eğitmen profili
    public class CatalogController : Controller
    {
        private const int PageSize = 9;

        private readonly CourseRepository _courseRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly UserRepository _userRepository;
        private readonly EnrollmentRepository _enrollmentRepository;
        private readonly LessonProgressRepository _progressRepository;
        private readonly IMapper _mapper;

        public CatalogController(CourseRepository courseRepository, CategoryRepository categoryRepository,
            UserRepository userRepository, EnrollmentRepository enrollmentRepository,
            LessonProgressRepository progressRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
            _enrollmentRepository = enrollmentRepository;
            _progressRepository = progressRepository;
            _mapper = mapper;
        }

        // Kurs listesi: kategori, seviye ve arama filtresi + sayfalama
        public async Task<IActionResult> Index(int? categoryId, string q, string level, int page = 1)
        {
            var query = _courseRepository.GetWithDetails().Where(c => c.IsActive && c.Category.IsActive);

            if (categoryId.HasValue)
                query = query.Where(c => c.CategoryId == categoryId.Value);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(c => c.Title.Contains(q) || c.ShortDescription.Contains(q) || c.Instructor.FullName.Contains(q));
            if (!string.IsNullOrWhiteSpace(level))
                query = query.Where(c => c.Level == level);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            if (page < 1) page = 1;

            var courses = await query.OrderByDescending(c => c.IsFeatured).ThenBy(c => c.Title)
                .Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();

            var categories = await _categoryRepository.GetAllWithCoursesAsync();
            var categoryModels = categories.Where(c => c.IsActive).Select(c =>
            {
                var m = _mapper.Map<CategoryModel>(c);
                m.CourseCount = c.Courses.Count(k => k.IsActive);
                return m;
            }).ToList();

            var model = new CatalogModel
            {
                Courses = _mapper.Map<List<CourseModel>>(courses),
                Categories = categoryModels,
                CategoryId = categoryId,
                Query = q,
                Level = level,
                Page = page,
                TotalPages = totalPages,
                TotalCount = totalCount
            };
            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var course = await _courseRepository.GetDetailAsync(id);
            if (course == null) return NotFound();

            var userId = User.GetUserId();
            var canPreviewInactive = User.IsInRole("Admin") || course.InstructorId == userId;
            if (!course.IsActive && !canPreviewInactive) return NotFound();

            var approvedReviews = course.Reviews.Where(r => r.IsActive).OrderByDescending(r => r.Created).ToList();

            var model = new CourseDetailModel
            {
                Course = _mapper.Map<CourseModel>(course),
                Instructor = _mapper.Map<UserModel>(course.Instructor),
                Lessons = _mapper.Map<List<LessonModel>>(course.Lessons.Where(l => l.IsActive).OrderBy(l => l.OrderNo)),
                Reviews = _mapper.Map<List<ReviewModel>>(approvedReviews)
            };
            foreach (var r in approvedReviews)
                model.RatingCounts[r.Rating]++;

            if (userId > 0)
            {
                model.IsEnrolled = course.Enrollments.Any(e => e.UserId == userId);
                model.HasReviewed = course.Reviews.Any(r => r.UserId == userId);
                if (model.IsEnrolled)
                    model.ProgressPercent = await _progressRepository.CalculateProgressAsync(userId, id);
            }
            model.NewReview.CourseId = id;

            return View(model);
        }

        public async Task<IActionResult> Instructor(int id)
        {
            var instructor = await _userRepository.GetByIdAsync(id);
            if (instructor == null || (instructor.Role != "Egitmen" && instructor.Role != "Admin"))
                return NotFound();

            var courses = await _courseRepository.GetWithDetails()
                .Where(c => c.InstructorId == id && c.IsActive).ToListAsync();
            var courseModels = _mapper.Map<List<CourseModel>>(courses);

            var reviews = courses.SelectMany(c => c.Reviews).Where(r => r.IsActive).ToList();

            var model = new InstructorProfileModel
            {
                Instructor = _mapper.Map<UserModel>(instructor),
                Courses = courseModels,
                StudentCount = courses.SelectMany(c => c.Enrollments).Select(e => e.UserId).Distinct().Count(),
                AverageRating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 1) : 0
            };
            return View(model);
        }
    }
}
