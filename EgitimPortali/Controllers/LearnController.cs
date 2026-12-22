using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Hubs;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EgitimPortali.Controllers
{
    // Genel arayüz - Öğrenci işlemleri: kayıt, ders izleme, ilerleme, yorum, sertifika
    [Authorize]
    public class LearnController : Controller
    {
        private readonly CourseRepository _courseRepository;
        private readonly LessonRepository _lessonRepository;
        private readonly EnrollmentRepository _enrollmentRepository;
        private readonly LessonProgressRepository _progressRepository;
        private readonly ReviewRepository _reviewRepository;
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IHubContext<AdminHub> _adminHub;

        public LearnController(CourseRepository courseRepository, LessonRepository lessonRepository,
            EnrollmentRepository enrollmentRepository, LessonProgressRepository progressRepository,
            ReviewRepository reviewRepository, UserRepository userRepository, IMapper mapper, INotyfService notyf,
            IHubContext<AdminHub> adminHub)
        {
            _courseRepository = courseRepository;
            _lessonRepository = lessonRepository;
            _enrollmentRepository = enrollmentRepository;
            _progressRepository = progressRepository;
            _reviewRepository = reviewRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _notyf = notyf;
            _adminHub = adminHub;
        }

        // Kurslarım
        public async Task<IActionResult> MyCourses()
        {
            var userId = User.GetUserId();
            var enrollments = await _enrollmentRepository.GetByUserAsync(userId);

            var list = new List<MyCourseModel>();
            foreach (var e in enrollments)
            {
                list.Add(new MyCourseModel
                {
                    Course = _mapper.Map<CourseModel>(e.Course),
                    ProgressPercent = await _progressRepository.CalculateProgressAsync(userId, e.CourseId),
                    IsCompleted = e.IsCompleted,
                    EnrollDate = e.Created
                });
            }
            return View(list);
        }

        // AJAX: Kursa kayıt ol
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = User.GetUserId();
            var course = await _courseRepository.GetByIdAsync(courseId);
            if (course == null || !course.IsActive)
                return Json(new { status = false, message = "Kurs bulunamadı!" });

            if (await _enrollmentRepository.GetAsync(userId, courseId) != null)
                return Json(new { status = false, message = "Bu kursa zaten kayıtlısınız." });

            await _enrollmentRepository.AddAsync(new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            });

            // SignalR: yöneticilere ve kursun eğitmenine anlık bildirim
            var text = $"{User.GetFullName()}, \"{course.Title}\" kursuna kayıt oldu.";
            await _adminHub.NotifyAdminsAsync(text, "fa-user-graduate", "info");
            await _adminHub.NotifyUserAsync(course.InstructorId, text, "fa-user-graduate", "info");
            await _adminHub.UpdateCountAsync("enrollmentCount", await _enrollmentRepository.CountAsync());

            return Json(new
            {
                status = true,
                message = "Kursa kaydınız yapıldı. İyi çalışmalar!",
                redirectUrl = Url.Action("Watch", new { courseId })
            });
        }

        // Ders izleme sayfası (önizleme dersleri kayıtsız da izlenebilir)
        [AllowAnonymous]
        public async Task<IActionResult> Watch(int courseId, int? lessonId)
        {
            var course = await _courseRepository.GetByIdAsync(courseId);
            if (course == null || !course.IsActive) return NotFound();

            var lessons = await _lessonRepository.GetByCourseAsync(courseId, onlyActive: true);
            if (!lessons.Any())
            {
                _notyf.Warning("Bu kursa henüz ders eklenmemiş.");
                return RedirectToAction("Detail", "Catalog", new { id = courseId });
            }

            var userId = User.GetUserId();
            var isEnrolled = userId > 0 && await _enrollmentRepository.GetAsync(userId, courseId) != null;
            var completedIds = isEnrolled ? await _progressRepository.GetCompletedLessonIdsAsync(userId, courseId) : new List<int>();

            // Ders seçilmemişse: tamamlanmamış ilk ders
            var current = lessonId.HasValue
                ? lessons.FirstOrDefault(l => l.Id == lessonId.Value)
                : lessons.FirstOrDefault(l => !completedIds.Contains(l.Id)) ?? lessons.First();
            if (current == null) return NotFound();

            if (!isEnrolled && !current.IsPreview)
            {
                _notyf.Warning("Bu dersi izlemek için kursa kayıt olmalısınız.");
                return RedirectToAction("Detail", "Catalog", new { id = courseId });
            }

            var index = lessons.IndexOf(current);
            var enrollment = isEnrolled ? await _enrollmentRepository.GetAsync(userId, courseId) : null;

            var model = new WatchModel
            {
                Course = _mapper.Map<CourseModel>(course),
                Lessons = _mapper.Map<List<LessonModel>>(lessons),
                CurrentLesson = _mapper.Map<LessonModel>(current),
                CompletedLessonIds = completedIds,
                ProgressPercent = isEnrolled ? await _progressRepository.CalculateProgressAsync(userId, courseId) : 0,
                IsCourseCompleted = enrollment?.IsCompleted ?? false,
                PrevLessonId = index > 0 ? lessons[index - 1].Id : null,
                NextLessonId = index < lessons.Count - 1 ? lessons[index + 1].Id : null
            };
            ViewBag.IsEnrolled = isEnrolled;
            return View(model);
        }

        // AJAX: Dersi tamamlandı olarak işaretle / işareti kaldır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLesson(int lessonId)
        {
            var userId = User.GetUserId();
            var lesson = await _lessonRepository.GetByIdAsync(lessonId);
            if (lesson == null)
                return Json(new { status = false, message = "Ders bulunamadı!" });

            var enrollment = await _enrollmentRepository.GetAsync(userId, lesson.CourseId);
            if (enrollment == null)
                return Json(new { status = false, message = "Önce kursa kayıt olmalısınız!" });

            var existing = _progressRepository.Where(p => p.UserId == userId && p.LessonId == lessonId).FirstOrDefault();
            bool completed;
            if (existing == null)
            {
                await _progressRepository.AddAsync(new LessonProgress
                {
                    UserId = userId,
                    LessonId = lessonId,
                    IsActive = true,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                });
                completed = true;
            }
            else
            {
                await _progressRepository.DeleteAsync(existing.Id);
                completed = false;
            }

            // Kurs ilerlemesini güncelle; %100 olunca kurs tamamlanır (sertifika açılır)
            var progress = await _progressRepository.CalculateProgressAsync(userId, lesson.CourseId);
            var courseCompleted = progress == 100;
            if (enrollment.IsCompleted != courseCompleted)
            {
                enrollment.IsCompleted = courseCompleted;
                enrollment.CompletedDate = courseCompleted ? DateTime.Now : null;
                enrollment.Updated = DateTime.Now;
                await _enrollmentRepository.UpdateAsync(enrollment);

                if (courseCompleted)
                {
                    // SignalR: kurs tamamlandı bildirimi
                    var course = await _courseRepository.GetByIdAsync(lesson.CourseId);
                    var text = $"{User.GetFullName()}, \"{course.Title}\" kursunu tamamladı ve sertifika aldı.";
                    await _adminHub.NotifyAdminsAsync(text, "fa-award", "warning");
                    await _adminHub.NotifyUserAsync(course.InstructorId, text, "fa-award", "warning");
                }
                await _adminHub.UpdateCountAsync("completedCount", await _enrollmentRepository.CountAsync(e => e.IsCompleted));
            }

            return Json(new
            {
                status = true,
                completed,
                progress,
                courseCompleted,
                certificateUrl = Url.Action("Certificate", new { courseId = lesson.CourseId }),
                message = courseCompleted
                    ? "Tebrikler! Kursu tamamladınız, sertifikanızı alabilirsiniz."
                    : (completed ? "Ders tamamlandı olarak işaretlendi." : "Dersin tamamlanma işareti kaldırıldı.")
            });
        }

        // Kursa yorum ve puan ekle (yönetici onayından sonra yayınlanır)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(ReviewModel model)
        {
            var userId = User.GetUserId();

            if (await _enrollmentRepository.GetAsync(userId, model.CourseId) == null)
            {
                _notyf.Error("Yorum yapabilmek için kursa kayıtlı olmalısınız!");
                return RedirectToAction("Detail", "Catalog", new { id = model.CourseId });
            }
            if (await _reviewRepository.AnyAsync(r => r.UserId == userId && r.CourseId == model.CourseId))
            {
                _notyf.Error("Bu kursa daha önce yorum yaptınız.");
                return RedirectToAction("Detail", "Catalog", new { id = model.CourseId });
            }
            if (!ModelState.IsValid)
            {
                _notyf.Error("Lütfen yorum ve puan alanlarını doldurunuz.");
                return RedirectToAction("Detail", "Catalog", new { id = model.CourseId });
            }

            await _reviewRepository.AddAsync(new Review
            {
                UserId = userId,
                CourseId = model.CourseId,
                Comment = model.Comment,
                Rating = model.Rating,
                IsActive = false,
                Created = DateTime.Now,
                Updated = DateTime.Now
            });

            // SignalR: onay bekleyen yorum bildirimi
            var reviewedCourse = await _courseRepository.GetByIdAsync(model.CourseId);
            await _adminHub.NotifyAdminsAsync($"{User.GetFullName()}, \"{reviewedCourse.Title}\" kursuna {model.Rating} yıldızlı yorum yaptı. Onay bekliyor.", "fa-comment", "warning");
            await _adminHub.UpdateCountAsync("pendingReviewCount", await _reviewRepository.CountAsync(r => !r.IsActive));

            _notyf.Success("Yorumunuz alındı. Yönetici onayından sonra yayınlanacaktır.");
            return RedirectToAction("Detail", "Catalog", new { id = model.CourseId });
        }

        // Tamamlama sertifikası
        public async Task<IActionResult> Certificate(int courseId)
        {
            var userId = User.GetUserId();
            var enrollment = await _enrollmentRepository.GetAsync(userId, courseId);
            if (enrollment == null || !enrollment.IsCompleted)
            {
                _notyf.Warning("Sertifika için kursun tüm derslerini tamamlamalısınız.");
                return RedirectToAction("MyCourses");
            }

            var course = await _courseRepository.GetDetailAsync(courseId);
            var user = await _userRepository.GetByIdAsync(userId);

            var model = new CertificateModel
            {
                FullName = user.FullName,
                CourseTitle = course.Title,
                InstructorName = course.Instructor.FullName,
                CompletedDate = enrollment.CompletedDate ?? enrollment.Updated,
                TotalMinutes = course.Lessons.Where(l => l.IsActive).Sum(l => l.DurationMinutes),
                CertificateNo = $"EP-{courseId:D3}-{userId:D4}-{enrollment.Id:D5}"
            };
            return View(model);
        }
    }
}
