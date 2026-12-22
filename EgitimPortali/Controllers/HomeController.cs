using System.Diagnostics;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Hubs;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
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
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IHubContext<AdminHub> _adminHub;

        public HomeController(UserRepository userRepository, CourseRepository courseRepository,
            CategoryRepository categoryRepository, LessonRepository lessonRepository,
            EnrollmentRepository enrollmentRepository, AnnouncementRepository announcementRepository,
            ContactMessageRepository messageRepository, IMapper mapper, INotyfService notyf,
            IFileProvider fileProvider, UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager, IHubContext<AdminHub> adminHub)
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
            _userManager = userManager;
            _signInManager = signInManager;
            _adminHub = adminHub;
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
                StudentCount = (await _userManager.GetUsersInRoleAsync("Uye")).Count,
                InstructorCount = (await _userManager.GetUsersInRoleAsync("Egitmen")).Count,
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
                model.FullName = User.GetFullName();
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

            // SignalR: yönetim paneline anlık bildirim
            await _adminHub.NotifyAdminsAsync($"{message.FullName} yeni bir mesaj gönderdi: {message.Subject}", "fa-envelope", "primary");
            await _adminHub.UpdateCountAsync("unreadMessageCount", await _messageRepository.CountAsync(m => !m.IsRead));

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

            // Identity: kullanıcıyı kullanıcı adıyla bul
            var user = await _userManager.FindByNameAsync(model.UserName);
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

            // Identity: parolayı kontrol et ve oturum aç (Cookie oluşturur)
            // lockoutOnFailure: true -> 3 hatalı girişte hesap 3 dakika kilitlenir
            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                var lockEnd = await _userManager.GetLockoutEndDateAsync(user) ?? DateTimeOffset.Now.AddMinutes(3);
                var minutes = Math.Max(1, Math.Ceiling((lockEnd - DateTimeOffset.Now).TotalMinutes));
                _notyf.Error($"Çok fazla hatalı giriş! Hesabınız {minutes} dakika kilitlendi.");
                return View(model);
            }
            if (!result.Succeeded)
            {
                var failCount = await _userManager.GetAccessFailedCountAsync(user);
                _notyf.Error($"Kullanıcı Adı veya Parola Geçersizdir! Hatalı giriş: {failCount}/3");
                return View(model);
            }

            _notyf.Success("Hoş geldiniz, " + user.FullName);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            // Rolüne göre yönlendir
            if (await _userManager.IsInRoleAsync(user, "Admin") || await _userManager.IsInRoleAsync(user, "Egitmen"))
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

            var user = new AppUser
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                PhotoUrl = "no-img.png",
                Bio = "",
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            if (model.PhotoFile != null)
                user.PhotoUrl = await FileHelper.SaveAsync(model.PhotoFile, _fileProvider, "userPhotos");

            // Identity: kullanıcıyı oluştur (parolayı kendisi şifreler, kullanıcı adı/e-posta tekrarını kontrol eder)
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                    _notyf.Error(error.Description);
                }
                return View(model);
            }

            // Yeni üyeye varsayılan "Uye" rolü verilir
            await _userManager.AddToRoleAsync(user, "Uye");

            // SignalR: yönetim paneline anlık bildirim
            await _adminHub.NotifyAdminsAsync($"Yeni üye kaydı: {user.FullName} ({user.UserName})", "fa-user-plus", "success");
            await _adminHub.UpdateCountAsync("userCount", await _userRepository.CountAsync());

            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız.");
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            // Identity: oturumu kapat (Cookie silinir)
            await _signInManager.SignOutAsync();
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
