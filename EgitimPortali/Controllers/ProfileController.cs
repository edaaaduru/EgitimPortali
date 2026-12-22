using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;

namespace EgitimPortali.Controllers
{
    // Kullanıcının kendi profil ve parola işlemleri (ASP.NET Identity ile)
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;

        public ProfileController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
            IMapper mapper, INotyfService notyf, IFileProvider fileProvider)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        // Profil sayfasında gösterilecek modeli hazırlar
        private async Task<ProfileModel> BuildModelAsync(AppUser user)
        {
            var model = _mapper.Map<ProfileModel>(user);
            var roles = await _userManager.GetRolesAsync(user);
            model.Roles = string.Join(", ", roles.Select(AuthHelper.RoleText));
            return model;
        }

        public async Task<IActionResult> Index()
        {
            // Identity: oturumdaki kullanıcıyı getir
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Logout", "Home");
            return View(await BuildModelAsync(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Logout", "Home");

            if (model.PhotoFile != null && !FileHelper.IsImage(model.PhotoFile))
                ModelState.AddModelError("PhotoFile", "Sadece resim dosyası yükleyebilirsiniz!");

            if (!ModelState.IsValid)
                return View(await BuildModelAsync(user));

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Bio = model.Bio;
            if (model.PhotoFile != null)
                user.PhotoUrl = await FileHelper.SaveAsync(model.PhotoFile, _fileProvider, "userPhotos");
            user.Updated = DateTime.Now;

            // Identity: güncelle (e-posta tekrarını da kontrol eder)
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    _notyf.Error(error.Description);
                return View(await BuildModelAsync(user));
            }

            // Cookie'deki ad ve fotoğraf bilgisini yenile
            await _signInManager.RefreshSignInAsync(user);

            _notyf.Success("Profiliniz güncellendi.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
                _notyf.Error(error);
                return RedirectToAction("Index");
            }

            var user = await _userManager.GetUserAsync(User);

            // Identity: mevcut parolayı doğrular ve yenisini şifreleyerek kaydeder
            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    _notyf.Error(error.Description);
                return RedirectToAction("Index");
            }

            await _signInManager.RefreshSignInAsync(user);
            _notyf.Success("Parolanız değiştirildi.");
            return RedirectToAction("Index");
        }
    }
}
