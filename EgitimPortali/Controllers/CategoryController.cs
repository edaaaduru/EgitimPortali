using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Hubs;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EgitimPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly CourseRepository _courseRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IHubContext<AdminHub> _adminHub;

        public CategoryController(CategoryRepository categoryRepository, CourseRepository courseRepository, IMapper mapper, INotyfService notyf,
            IHubContext<AdminHub> adminHub)
        {
            _categoryRepository = categoryRepository;
            _courseRepository = courseRepository;
            _mapper = mapper;
            _notyf = notyf;
            _adminHub = adminHub;
        }

        // SignalR: kategori sayısını ve bildirimi panele gönderir (hocanın örneğindeki gibi)
        private async Task SendCategoryUpdateAsync(string message)
        {
            await _adminHub.NotifyAdminsAsync(message, "fa-folder-open", "secondary");
            await _adminHub.UpdateCountAsync("categoryCount", await _categoryRepository.CountAsync(c => c.IsActive));
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllWithCoursesAsync();
            var models = _mapper.Map<List<CategoryModel>>(categories);
            return View(models);
        }

        public IActionResult Add()
        {
            return View(new CategoryModel { IsActive = true, Icon = "fa-book" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CategoryModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _categoryRepository.AnyAsync(c => c.Name == model.Name))
            {
                _notyf.Error("Girilen Kategori Adı Kayıtlıdır!");
                return View(model);
            }

            var category = _mapper.Map<Category>(model);
            category.Created = DateTime.Now;
            category.Updated = DateTime.Now;
            await _categoryRepository.AddAsync(category);
            await SendCategoryUpdateAsync($"Kategori eklendi: {category.Name}");
            _notyf.Success("Kategori Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CategoryModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _categoryRepository.AnyAsync(c => c.Name == model.Name && c.Id != model.Id))
            {
                _notyf.Error("Girilen Kategori Adı Kayıtlıdır!");
                return View(model);
            }

            var category = await _categoryRepository.GetByIdAsync(model.Id);
            if (category == null) return NotFound();
            category.Name = model.Name;
            category.Description = model.Description;
            category.Icon = model.Icon;
            category.IsActive = model.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);
            await SendCategoryUpdateAsync($"Kategori güncellendi: {category.Name}");
            _notyf.Success("Kategori Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(CategoryModel model)
        {
            if (await _courseRepository.AnyAsync(c => c.CategoryId == model.Id))
            {
                _notyf.Error("Bu kategoriye ait kurslar var! Önce kursları başka kategoriye taşıyınız.");
                return RedirectToAction("Index");
            }

            await _categoryRepository.DeleteAsync(model.Id);
            await SendCategoryUpdateAsync("Bir kategori silindi.");
            _notyf.Success("Kategori Silindi.");
            return RedirectToAction("Index");
        }
    }
}
