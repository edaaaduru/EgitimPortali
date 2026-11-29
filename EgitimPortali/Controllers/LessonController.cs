using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers
{
    // Yönetim paneli - Bir kursun dersleri
    [Authorize(Roles = "Admin,Egitmen")]
    public class LessonController : Controller
    {
        private readonly LessonRepository _lessonRepository;
        private readonly CourseRepository _courseRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public LessonController(LessonRepository lessonRepository, CourseRepository courseRepository, IMapper mapper, INotyfService notyf)
        {
            _lessonRepository = lessonRepository;
            _courseRepository = courseRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        // Kurs bulunamazsa veya kullanıcının yetkisi yoksa null döner
        private async Task<Course> GetManagedCourseAsync(int courseId)
        {
            var course = await _courseRepository.GetByIdAsync(courseId);
            if (course == null) return null;
            if (!User.IsInRole("Admin") && course.InstructorId != User.GetUserId()) return null;
            return course;
        }

        public async Task<IActionResult> Index(int courseId)
        {
            var course = await GetManagedCourseAsync(courseId);
            if (course == null) return RedirectToAction("AccessDenied", "Home");

            ViewBag.Course = course;
            var lessons = await _lessonRepository.GetByCourseAsync(courseId);
            return View(_mapper.Map<List<LessonModel>>(lessons));
        }

        public async Task<IActionResult> Add(int courseId)
        {
            var course = await GetManagedCourseAsync(courseId);
            if (course == null) return RedirectToAction("AccessDenied", "Home");

            var nextOrder = await _lessonRepository.CountAsync(l => l.CourseId == courseId) + 1;
            return View(new LessonModel
            {
                CourseId = courseId,
                CourseTitle = course.Title,
                OrderNo = nextOrder,
                DurationMinutes = 10,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(LessonModel model)
        {
            var course = await GetManagedCourseAsync(model.CourseId);
            if (course == null) return RedirectToAction("AccessDenied", "Home");

            if (!string.IsNullOrWhiteSpace(model.VideoUrl) && model.EmbedUrl == null)
                ModelState.AddModelError("VideoUrl", "Geçerli bir YouTube bağlantısı giriniz!");

            if (!ModelState.IsValid)
            {
                model.CourseTitle = course.Title;
                return View(model);
            }

            var lesson = _mapper.Map<Lesson>(model);
            lesson.Id = 0;
            lesson.Created = DateTime.Now;
            lesson.Updated = DateTime.Now;
            await _lessonRepository.AddAsync(lesson);
            _notyf.Success("Ders Eklendi.");
            return RedirectToAction("Index", new { courseId = model.CourseId });
        }

        public async Task<IActionResult> Update(int id)
        {
            var lesson = await _lessonRepository.GetByIdAsync(id);
            if (lesson == null) return NotFound();
            var course = await GetManagedCourseAsync(lesson.CourseId);
            if (course == null) return RedirectToAction("AccessDenied", "Home");

            var model = _mapper.Map<LessonModel>(lesson);
            model.CourseTitle = course.Title;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(LessonModel model)
        {
            var lesson = await _lessonRepository.GetByIdAsync(model.Id);
            if (lesson == null) return NotFound();
            var course = await GetManagedCourseAsync(lesson.CourseId);
            if (course == null) return RedirectToAction("AccessDenied", "Home");

            if (!string.IsNullOrWhiteSpace(model.VideoUrl) && model.EmbedUrl == null)
                ModelState.AddModelError("VideoUrl", "Geçerli bir YouTube bağlantısı giriniz!");

            if (!ModelState.IsValid)
            {
                model.CourseTitle = course.Title;
                return View(model);
            }

            lesson.Title = model.Title;
            lesson.Content = model.Content;
            lesson.VideoUrl = model.VideoUrl;
            lesson.OrderNo = model.OrderNo;
            lesson.DurationMinutes = model.DurationMinutes;
            lesson.IsPreview = model.IsPreview;
            lesson.IsActive = model.IsActive;
            lesson.Updated = DateTime.Now;
            await _lessonRepository.UpdateAsync(lesson);
            _notyf.Success("Ders Güncellendi.");
            return RedirectToAction("Index", new { courseId = lesson.CourseId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var lesson = await _lessonRepository.GetByIdAsync(id);
            if (lesson == null) return NotFound();
            var course = await GetManagedCourseAsync(lesson.CourseId);
            if (course == null) return RedirectToAction("AccessDenied", "Home");

            var model = _mapper.Map<LessonModel>(lesson);
            model.CourseTitle = course.Title;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(LessonModel model)
        {
            var lesson = await _lessonRepository.GetByIdAsync(model.Id);
            if (lesson == null) return NotFound();
            var course = await GetManagedCourseAsync(lesson.CourseId);
            if (course == null) return RedirectToAction("AccessDenied", "Home");

            await _lessonRepository.DeleteAsync(lesson.Id);
            _notyf.Success("Ders Silindi.");
            return RedirectToAction("Index", new { courseId = lesson.CourseId });
        }
    }
}
