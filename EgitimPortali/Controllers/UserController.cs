using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace EgitimPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly CourseRepository _courseRepository;
        private readonly EnrollmentRepository _enrollmentRepository;
        private readonly LessonProgressRepository _progressRepository;
        private readonly ReviewRepository _reviewRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly IConfiguration _config;

        public static readonly string[] Roles = { "Admin", "Egitmen", "Uye" };

        public UserController(UserRepository userRepository, CourseRepository courseRepository,
            EnrollmentRepository enrollmentRepository, LessonProgressRepository progressRepository,
            ReviewRepository reviewRepository, IMapper mapper, INotyfService notyf,
            IFileProvider fileProvider, IConfiguration config)
        {
            _userRepository = userRepository;
            _courseRepository = courseRepository;
            _enrollmentRepository = enrollmentRepository;
            _progressRepository = progressRepository;
            _reviewRepository = reviewRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.Where(u => true).OrderBy(u => u.Role).ThenBy(u => u.FullName).ToListAsync();
            return View(_mapper.Map<List<UserModel>>(users));
        }

        public IActionResult Add()
        {
            return View(new RegisterModel { Role = "Uye" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RegisterModel model)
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
                Role = Roles.Contains(model.Role) ? model.Role : "Uye",
                PhotoUrl = "no-img.png",
                Bio = "",
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            if (model.PhotoFile != null)
                user.PhotoUrl = await FileHelper.SaveAsync(model.PhotoFile, _fileProvider, "userPhotos");

            await _userRepository.AddAsync(user);
            _notyf.Success("Kullanıcı Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return NotFound();
            return View(_mapper.Map<UserModel>(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.PhotoUrl = user.PhotoUrl;
                return View(model);
            }

            if (await _userRepository.AnyAsync(u => u.Email == model.Email && u.Id != model.Id))
            {
                _notyf.Error("Girilen E-Posta Adresi Başka Bir Kullanıcıya Aittir!");
                model.PhotoUrl = user.PhotoUrl;
                return View(model);
            }

            // Sistemde en az bir yönetici kalmalı
            if (user.Role == "Admin" && model.Role != "Admin" && await _userRepository.CountAsync(u => u.Role == "Admin") < 2)
            {
                _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                model.PhotoUrl = user.PhotoUrl;
                return View(model);
            }

            // Kursu olan eğitmen, üye yapılamaz
            if (user.Role == "Egitmen" && model.Role == "Uye" && await _courseRepository.AnyAsync(c => c.InstructorId == user.Id))
            {
                _notyf.Error("Bu eğitmenin kursları var! Önce kursları başka eğitmene aktarınız.");
                model.PhotoUrl = user.PhotoUrl;
                return View(model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Role = Roles.Contains(model.Role) ? model.Role : user.Role;
            user.Bio = model.Bio;
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;
            await _userRepository.UpdateAsync(user);
            _notyf.Success("Kullanıcı Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return NotFound();
            return View(_mapper.Map<UserModel>(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null) return NotFound();

            if (user.Id == User.GetUserId())
            {
                _notyf.Error("Kendi hesabınızı silemezsiniz!");
                return RedirectToAction("Index");
            }
            if (user.Role == "Admin" && await _userRepository.CountAsync(u => u.Role == "Admin") < 2)
            {
                _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                return RedirectToAction("Index");
            }
            if (await _courseRepository.AnyAsync(c => c.InstructorId == user.Id))
            {
                _notyf.Error("Bu kullanıcının eğitmeni olduğu kurslar var! Önce kursları başka eğitmene aktarınız.");
                return RedirectToAction("Index");
            }

            // Kullanıcıya bağlı kayıtları temizle
            await _progressRepository.DeleteRangeAsync(await _progressRepository.Where(p => p.UserId == user.Id).ToListAsync());
            await _reviewRepository.DeleteRangeAsync(await _reviewRepository.Where(r => r.UserId == user.Id).ToListAsync());
            await _enrollmentRepository.DeleteRangeAsync(await _enrollmentRepository.Where(e => e.UserId == user.Id).ToListAsync());

            await _userRepository.DeleteAsync(user.Id);
            _notyf.Success("Kullanıcı Silindi.");
            return RedirectToAction("Index");
        }
    }
}
