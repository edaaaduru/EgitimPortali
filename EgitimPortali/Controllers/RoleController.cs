using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Models;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    // Yönetim paneli - Rol (yetki) yönetimi (ASP.NET Identity RoleManager)
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager,
            IMapper mapper, INotyfService notyf)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Id).ToListAsync();
            var models = new List<RoleModel>();
            foreach (var role in roles)
            {
                var model = _mapper.Map<RoleModel>(role);
                model.UserCount = (await _userManager.GetUsersInRoleAsync(role.Name)).Count;
                models.Add(model);
            }
            return View(models);
        }

        public IActionResult Add()
        {
            return View(new RoleModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Identity: rol oluştur (aynı isimde rol varsa hata döner)
            var result = await _roleManager.CreateAsync(new AppRole { Name = model.Name, Description = model.Description });
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    _notyf.Error(error.Description);
                return View(model);
            }

            _notyf.Success("Rol Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) return NotFound();
            return View(_mapper.Map<RoleModel>(role));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id.ToString());
            if (role == null) return NotFound();

            // Sistem rollerinin adı değiştirilemez (kodda [Authorize(Roles=...)] ile kullanılıyor)
            if (RoleModel.SystemRoles.Contains(role.Name))
                model.Name = role.Name;

            if (!ModelState.IsValid)
                return View(model);

            role.Name = model.Name;
            role.Description = model.Description;

            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    _notyf.Error(error.Description);
                return View(model);
            }

            _notyf.Success("Rol Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) return NotFound();

            var model = _mapper.Map<RoleModel>(role);
            model.UserCount = (await _userManager.GetUsersInRoleAsync(role.Name)).Count;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id.ToString());
            if (role == null) return NotFound();

            if (RoleModel.SystemRoles.Contains(role.Name))
            {
                _notyf.Error("Sistem rolleri (Admin, Egitmen, Uye) silinemez!");
                return RedirectToAction("Index");
            }
            if ((await _userManager.GetUsersInRoleAsync(role.Name)).Any())
            {
                _notyf.Error("Bu role sahip kullanıcılar var! Önce kullanıcılardan bu rolü kaldırınız.");
                return RedirectToAction("Index");
            }

            await _roleManager.DeleteAsync(role);
            _notyf.Success("Rol Silindi.");
            return RedirectToAction("Index");
        }
    }
}
