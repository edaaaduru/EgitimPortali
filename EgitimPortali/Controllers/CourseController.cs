using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using EgitimPortali.Hubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace EgitimPortali.Controllers
{
    // Yönetim paneli - Kurs işlemleri (Eğitmen sadece kendi kurslarını yönetir)
    [Authorize(Roles = "Admin,Egitmen")]
    public class CourseController : Controller
    {
        private readonly CourseRepository _courseRepository;
        private readonly LessonProgressRepository _progressRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHubContext<AdminHub> _adminHub;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;

        public static readonly string[] Levels = { "Başlangıç", "Orta", "İleri" };

        public CourseController(CourseRepository courseRepository, CategoryRepository categoryRepository,
            UserManager<AppUser> userManager, IMapper mapper, INotyfService notyf, IFileProvider fileProvider,
            IHubContext<AdminHub> adminHub, LessonProgressRepository progressRepository)
        {
            _courseRepository = courseRepository;
            _progressRepository = progressRepository;
            _categoryRepository = categoryRepository;
            _userManager = userManager;
            _adminHub = adminHub;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        private bool IsAdmin => User.IsInRole("Admin");

        private bool CanManage(Course course) => IsAdmin || course.InstructorId == User.GetUserId();

        // Form açılır listeleri
        private async Task LoadListsAsync()
        {
            var categories = await _categoryRepository.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            ViewBag.Categories = categories.Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() }).ToList();

            // Identity: Eğitmen ve Admin rolündeki kullanıcılar
            var instructors = (await _userManager.GetUsersInRoleAsync("Egitmen"))
                .Concat(await _userManager.GetUsersInRoleAsync("Admin"))
                .DistinctBy(u => u.Id).OrderBy(u => u.FullName).ToList();
            ViewBag.Instructors = instructors.Select(u => new SelectListItem { Text = u.FullName, Value = u.Id.ToString() }).ToList();

            ViewBag.Levels = Levels.Select(l => new SelectListItem { Text = l, Value = l }).ToList();
        }

        public async Task<IActionResult> Index()
        {
            var query = _courseRepository.GetWithDetails();
            if (!IsAdmin)
            {
                var userId = User.GetUserId();
                query = query.Where(c => c.InstructorId == userId);
            }
            var courses = await query.OrderByDescending(c => c.Created).ToListAsync();
            return View(_mapper.Map<List<CourseModel>>(courses));
        }

        // Kursu alan öğrenciler: ilerleme durumu ve yorumlarıyla birlikte
        public async Task<IActionResult> Students(int id)
        {
            var course = await _courseRepository.GetDetailAsync(id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return RedirectToAction("AccessDenied", "Home");

            var lessonCount = course.Lessons.Count(l => l.IsActive);
            var completedCounts = await _progressRepository.GetCompletedCountsByUserAsync(id);

            var students = course.Enrollments
                .Where(e => e.User != null)
                .OrderByDescending(e => e.Created)
                .Select(e =>
                {
                    var review = course.Reviews.FirstOrDefault(r => r.UserId == e.UserId);
                    return new CourseStudentModel
                    {
                        UserId = e.UserId,
                        FullName = e.User.FullName,
                        PhotoUrl = e.User.PhotoUrl,
                        EnrolledDate = e.Created,
                        IsCompleted = e.IsCompleted,
                        ProgressPercent = e.IsCompleted ? 100
                            : lessonCount == 0 ? 0
                            : (int)Math.Round(completedCounts.GetValueOrDefault(e.UserId) * 100.0 / lessonCount),
                        HasReviewed = review != null,
                        Rating = review?.Rating,
                        Comment = review?.Comment,
                        ReviewApproved = review?.IsActive ?? false
                    };
                })
                .ToList();

            ViewBag.Course = _mapper.Map<CourseModel>(course);
            return View(students);
        }

        public async Task<IActionResult> Add()
        {
            await LoadListsAsync();
            return View(new CourseModel { IsActive = true, Level = "Başlangıç", InstructorId = User.GetUserId() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CourseModel model)
        {
            if (model.PhotoFile != null && !FileHelper.IsImage(model.PhotoFile))
                ModelState.AddModelError("PhotoFile", "Sadece resim dosyası yükleyebilirsiniz!");

            if (!ModelState.IsValid)
            {
                await LoadListsAsync();
                return View(model);
            }

            if (await _courseRepository.AnyAsync(c => c.Title == model.Title))
            {
                _notyf.Error("Bu isimde bir kurs zaten kayıtlı!");
                await LoadListsAsync();
                return View(model);
            }

            var course = new Course
            {
                Title = model.Title,
                ShortDescription = model.ShortDescription,
                Description = model.Description,
                Level = model.Level,
                Price = model.Price,
                IsFeatured = IsAdmin && model.IsFeatured,
                IsActive = model.IsActive,
                CategoryId = model.CategoryId,
                InstructorId = IsAdmin ? model.InstructorId : User.GetUserId(),
                ImageUrl = "no-course.svg",
                Created = DateTime.Now,
                Updated = DateTime.Now
            };

            if (model.PhotoFile != null)
                course.ImageUrl = await FileHelper.SaveAsync(model.PhotoFile, _fileProvider, "coursePhotos");

            await _courseRepository.AddAsync(course);

            // SignalR: panele anlık bildirim
            await _adminHub.NotifyAdminsAsync($"Yeni kurs eklendi: {course.Title}", "fa-book-open", "info");
            await _adminHub.UpdateCountAsync("courseCount", await _courseRepository.CountAsync());

            _notyf.Success("Kurs Eklendi. Şimdi derslerini ekleyebilirsiniz.");
            return RedirectToAction("Index", "Lesson", new { courseId = course.Id });
        }

        public async Task<IActionResult> Update(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return RedirectToAction("AccessDenied", "Home");

            await LoadListsAsync();
            return View(_mapper.Map<CourseModel>(course));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CourseModel model)
        {
            var course = await _courseRepository.GetByIdAsync(model.Id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return RedirectToAction("AccessDenied", "Home");

            if (model.PhotoFile != null && !FileHelper.IsImage(model.PhotoFile))
                ModelState.AddModelError("PhotoFile", "Sadece resim dosyası yükleyebilirsiniz!");

            if (!ModelState.IsValid)
            {
                model.ImageUrl = course.ImageUrl;
                await LoadListsAsync();
                return View(model);
            }

            course.Title = model.Title;
            course.ShortDescription = model.ShortDescription;
            course.Description = model.Description;
            course.Level = model.Level;
            course.Price = model.Price;
            course.IsActive = model.IsActive;
            course.CategoryId = model.CategoryId;
            if (IsAdmin)
            {
                course.IsFeatured = model.IsFeatured;
                course.InstructorId = model.InstructorId;
            }
            if (model.PhotoFile != null)
                course.ImageUrl = await FileHelper.SaveAsync(model.PhotoFile, _fileProvider, "coursePhotos");
            course.Updated = DateTime.Now;

            await _courseRepository.UpdateAsync(course);
            _notyf.Success("Kurs Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseRepository.GetWithDetails().FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return RedirectToAction("AccessDenied", "Home");
            return View(_mapper.Map<CourseModel>(course));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(CourseModel model)
        {
            var course = await _courseRepository.GetByIdAsync(model.Id);
            if (course == null) return NotFound();
            if (!CanManage(course)) return RedirectToAction("AccessDenied", "Home");

            // Dersler, kayıtlar ve yorumlar veritabanında Cascade ile birlikte silinir
            await _courseRepository.DeleteAsync(course.Id);
            await _adminHub.UpdateCountAsync("courseCount", await _courseRepository.CountAsync());
            _notyf.Success("Kurs Silindi.");
            return RedirectToAction("Index");
        }
    }
}
