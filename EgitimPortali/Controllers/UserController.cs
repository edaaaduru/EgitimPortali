using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Hubs;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace EgitimPortali.Controllers
{
    // Yönetim paneli - Kullanıcı yönetimi ve rol atama (ASP.NET Identity)
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserRepository _userRepository;
        private readonly CourseRepository _courseRepository;
        private readonly EnrollmentRepository _enrollmentRepository;
        private readonly LessonProgressRepository _progressRepository;
        private readonly ReviewRepository _reviewRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly IHubContext<AdminHub> _adminHub;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,
            UserRepository userRepository, CourseRepository courseRepository,
            EnrollmentRepository enrollmentRepository, LessonProgressRepository progressRepository,
            ReviewRepository reviewRepository, IMapper mapper, INotyfService notyf,
            IFileProvider fileProvider, IHubContext<AdminHub> adminHub)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userRepository = userRepository;
            _courseRepository = courseRepository;
            _enrollmentRepository = enrollmentRepository;
            _progressRepository = progressRepository;
            _reviewRepository = reviewRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _adminHub = adminHub;
        }

        // AppUser -> UserModel (rolleri ve kilit durumuyla birlikte)
        private async Task<UserModel> ToModelAsync(AppUser user)
        {
            var model = _mapper.Map<UserModel>(user);
            model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            model.IsLockedOut = await _userManager.IsLockedOutAsync(user);
            return model;
        }

        private async Task LoadRolesAsync()
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Id).ToListAsync();
            ViewBag.Roles = roles.Select(r => new SelectListItem { Text = AuthHelper.RoleText(r.Name), Value = r.Name }).ToList();
        }

        private async Task<int> AdminCountAsync() => (await _userManager.GetUsersInRoleAsync("Admin")).Count;

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(u => u.FullName).ToListAsync();
            var models = new List<UserModel>();
            foreach (var user in users)
                models.Add(await ToModelAsync(user));
            return View(models.OrderBy(m => m.Role).ToList());
        }

        public async Task<IActionResult> Add()
        {
            await LoadRolesAsync();
            return View(new RegisterModel { Role = "Uye" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RegisterModel model)
        {
            if (model.PhotoFile != null && !FileHelper.IsImage(model.PhotoFile))
                ModelState.AddModelError("PhotoFile", "Sadece resim dosyası yükleyebilirsiniz!");
            if (!ModelState.IsValid)
            {
                await LoadRolesAsync();
                return View(model);
            }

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

            // Identity: kullanıcı oluştur
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    _notyf.Error(error.Description);
                await LoadRolesAsync();
                return View(model);
            }

            // Identity: seçilen rolü ata
            var role = await _roleManager.RoleExistsAsync(model.Role ?? "") ? model.Role : "Uye";
            await _userManager.AddToRoleAsync(user, role);

            await _adminHub.UpdateCountAsync("userCount", await _userRepository.CountAsync());
            _notyf.Success("Kullanıcı Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();
            return View(await ToModelAsync(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
                return View(await ToModelAsync(user));

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Bio = model.Bio;
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    _notyf.Error(error.Description);
                return View(await ToModelAsync(user));
            }

            // Yönetici yeni parola girdiyse: Identity ile parolayı sıfırla
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                if (!passResult.Succeeded)
                {
                    foreach (var error in passResult.Errors)
                        _notyf.Error(error.Description);
                    return View(await ToModelAsync(user));
                }
            }

            _notyf.Success("Kullanıcı Güncellendi.");
            return RedirectToAction("Index");
        }

        // Hatalı girişler yüzünden kilitlenen hesabın kilidini açar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
            _notyf.Success($"{user.FullName} hesabının kilidi açıldı.");
            return RedirectToAction("Index");
        }

        // ---------- Rol atama ----------

        public async Task<IActionResult> Roles(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);
            var roles = await _roleManager.Roles.OrderBy(r => r.Id).ToListAsync();

            var model = new UserRolesModel
            {
                UserId = user.Id,
                UserName = user.UserName,
                FullName = user.FullName,
                PhotoUrl = user.PhotoUrl,
                Roles = roles.Select(r => new RoleCheckItem
                {
                    RoleName = r.Name,
                    Description = r.Description,
                    IsAssigned = userRoles.Contains(r.Name)
                }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Roles(UserRolesModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());
            if (user == null) return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);
            var selectedRoles = model.Roles.Where(r => r.IsAssigned).Select(r => r.RoleName).ToList();

            if (!selectedRoles.Any())
            {
                _notyf.Error("Kullanıcının en az bir rolü olmalıdır!");
                return RedirectToAction("Roles", new { id = user.Id });
            }

            // Sistemde en az bir yönetici kalmalı
            if (currentRoles.Contains("Admin") && !selectedRoles.Contains("Admin") && await AdminCountAsync() < 2)
            {
                _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                return RedirectToAction("Roles", new { id = user.Id });
            }

            // Kursu olan eğitmenin Eğitmen rolü kaldırılamaz
            if (currentRoles.Contains("Egitmen") && !selectedRoles.Contains("Egitmen")
                && await _courseRepository.AnyAsync(c => c.InstructorId == user.Id))
            {
                _notyf.Error("Bu eğitmenin kursları var! Önce kursları başka eğitmene aktarınız.");
                return RedirectToAction("Roles", new { id = user.Id });
            }

            // Identity: rolleri güncelle
            await _userManager.RemoveFromRolesAsync(user, currentRoles.Except(selectedRoles));
            await _userManager.AddToRolesAsync(user, selectedRoles.Except(currentRoles));

            // Not: Roller Cookie'de saklandığı için kullanıcı yeni rolleriyle bir sonraki girişinde tanınır
            _notyf.Success($"{user.FullName} kullanıcısının rolleri güncellendi. Değişiklik kullanıcının bir sonraki girişinde geçerli olur.");
            return RedirectToAction("Index");
        }

        // ---------- Silme ----------

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();
            return View(await ToModelAsync(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null) return NotFound();

            if (user.Id == User.GetUserId())
            {
                _notyf.Error("Kendi hesabınızı silemezsiniz!");
                return RedirectToAction("Index");
            }
            if (await _userManager.IsInRoleAsync(user, "Admin") && await AdminCountAsync() < 2)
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

            // Identity: kullanıcıyı sil (rol eşleşmeleri de silinir)
            await _userManager.DeleteAsync(user);

            await _adminHub.UpdateCountAsync("userCount", await _userRepository.CountAsync());
            _notyf.Success("Kullanıcı Silindi.");
            return RedirectToAction("Index");
        }
    }
}
