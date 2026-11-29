using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Helpers;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;

namespace EgitimPortali.Controllers
{
    // Kullanıcının kendi profil ve parola işlemleri
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly IConfiguration _config;

        public ProfileController(UserRepository userRepository, IMapper mapper, INotyfService notyf,
            IFileProvider fileProvider, IConfiguration config)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userRepository.GetByIdAsync(User.GetUserId());
            if (user == null) return RedirectToAction("Logout", "Home");
            return View(_mapper.Map<ProfileModel>(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileModel model)
        {
            var user = await _userRepository.GetByIdAsync(User.GetUserId());
            if (user == null) return RedirectToAction("Logout", "Home");

            if (model.PhotoFile != null && !FileHelper.IsImage(model.PhotoFile))
                ModelState.AddModelError("PhotoFile", "Sadece resim dosyası yükleyebilirsiniz!");

            if (!ModelState.IsValid)
            {
                model.PhotoUrl = user.PhotoUrl;
                model.UserName = user.UserName;
                model.Role = user.Role;
                return View(model);
            }

            if (await _userRepository.AnyAsync(u => u.Email == model.Email && u.Id != user.Id))
            {
                _notyf.Error("Girilen E-Posta Adresi Başka Bir Kullanıcıya Aittir!");
                model.PhotoUrl = user.PhotoUrl;
                model.UserName = user.UserName;
                model.Role = user.Role;
                return View(model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Bio = model.Bio;
            if (model.PhotoFile != null)
                user.PhotoUrl = await FileHelper.SaveAsync(model.PhotoFile, _fileProvider, "userPhotos");
            user.Updated = DateTime.Now;
            await _userRepository.UpdateAsync(user);

            // Cookie'deki ad ve fotoğraf bilgisini yenile
            await AuthHelper.SignInAsync(HttpContext, user, true);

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

            var user = await _userRepository.GetByIdAsync(User.GetUserId());
            if (user.Password != PasswordHelper.Hash(model.CurrentPassword, _config))
            {
                _notyf.Error("Mevcut parolanız hatalı!");
                return RedirectToAction("Index");
            }

            user.Password = PasswordHelper.Hash(model.NewPassword, _config);
            user.Updated = DateTime.Now;
            await _userRepository.UpdateAsync(user);
            _notyf.Success("Parolanız değiştirildi.");
            return RedirectToAction("Index");
        }
    }
}
