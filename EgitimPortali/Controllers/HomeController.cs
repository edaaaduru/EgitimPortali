using System.Diagnostics;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace EgitimPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly CourseRepository _courseRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly LessonRepository _lessonRepository;
        private readonly EnrollmentRepository _enrollmentRepository;
        private readonly AnnouncementRepository _announcementRepository;
        private readonly ContactMessageRepository _messageRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly IConfiguration _config;

        public HomeController(UserRepository userRepository, CourseRepository courseRepository,
            CategoryRepository categoryRepository, LessonRepository lessonRepository,
            EnrollmentRepository enrollmentRepository, AnnouncementRepository announcementRepository,
            ContactMessageRepository messageRepository, IMapper mapper, INotyfService notyf,
            IFileProvider fileProvider, IConfiguration config)
        {
            _userRepository = userRepository;
            _courseRepository = courseRepository;
            _categoryRepository = categoryRepository;
            _lessonRepository = lessonRepository;
            _enrollmentRepository = enrollmentRepository;
            _announcementRepository = announcementRepository;
            _messageRepository = messageRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepository.GetWithDetails()
                .Where(c => c.IsActive && c.Category.IsActive)
                .ToListAsync();

            // Önce öne çıkanlar, sonra en çok kayıt alanlar
            var featured = courses
                .OrderByDescending(c => c.IsFeatured)
                .ThenByDescending(c => c.Enrollments.Count)
                .Take(6).ToList();

            var categories = await _categoryRepository.GetAllWithCoursesAsync();
            var categoryModels = categories.Where(c => c.IsActive).Select(c =>
            {
                var m = _mapper.Map<CategoryModel>(c);
                m.CourseCount = c.Courses.Count(k => k.IsActive);
                return m;
            }).ToList();

            var announcements = await _announcementRepository.Where(a => a.IsActive)
                .OrderByDescending(a => a.Created).Take(3).ToListAsync();

            var model = new HomeIndexModel
            {
                FeaturedCourses = _mapper.Map<List<CourseModel>>(featured),
                Categories = categoryModels,
                Announcements = _mapper.Map<List<AnnouncementModel>>(announcements),
                CourseCount = courses.Count,
                StudentCount = await _userRepository.CountAsync(u => u.Role == "Uye"),
                InstructorCount = await _userRepository.CountAsync(u => u.Role == "Egitmen"),
                LessonCount = await _lessonRepository.CountAsync(l => l.IsActive)
            };
            return View(model);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            var model = new ContactMessageModel();
            if (User.Identity.IsAuthenticated)
            {
                model.FullName = User.Identity.Name;
                model.Email = User.FindFirst("Email")?.Value;
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessageModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var message = _mapper.Map<ContactMessage>(model);
            message.Id = 0;
            message.IsRead = false;
            message.IsActive = true;
            message.Created = DateTime.Now;
            message.Updated = DateTime.Now;
            await _messageRepository.AddAsync(message);

            _notyf.Success("Mesajınız iletildi. En kısa sürede dönüş yapılacaktır.");
            return RedirectToAction("Contact");
        }

        // ---------- Üyelik işlemleri ----------

        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index");
            return View(new LoginModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var hashedPass = PasswordHelper.Hash(model.Password, _config);
            var user = await _userRepository
                .Where(u => u.UserName == model.UserName && u.Password == hashedPass)
                .SingleOrDefaultAsync();

            if (user == null)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }
            if (!user.IsActive)
            {
                _notyf.Error("Hesabınız pasif durumdadır. Lütfen yönetici ile iletişime geçiniz.");
                return View(model);
            }

            await AuthHelper.SignInAsync(HttpContext, user, model.KeepMe);
            _notyf.Success("Hoş geldiniz, " + user.FullName);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            if (user.Role == "Admin" || user.Role == "Egitmen")
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("MyCourses", "Learn");
        }

        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (model.PhotoFile != null && !FileHelper.IsImage(model.PhotoFile))
                ModelState.AddModelError("PhotoFile", "Sadece resim dosyası yükleyebilirsiniz!");
            if (!ModelState.IsValid)
                return View(model);

            if (await _userRepository.AnyAsync(u => u.UserName == model.UserName))
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }
            if (await _userRepository.AnyAsync(u => u.Email == model.Email))
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                Password = PasswordHelper.Hash(model.Password, _config),
                Role = "Uye",
                PhotoUrl = "no-img.png",
                Bio = "",
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            if (model.PhotoFile != null)
                user.PhotoUrl = await FileHelper.SaveAsync(model.PhotoFile, _fileProvider, "userPhotos");

            await _userRepository.AddAsync(user);
            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız.");
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            _notyf.Information("Oturum kapatıldı.");
            return RedirectToAction("Index");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
