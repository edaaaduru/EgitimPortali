using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AnnouncementController : Controller
    {
        private readonly AnnouncementRepository _announcementRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public AnnouncementController(AnnouncementRepository announcementRepository, IMapper mapper, INotyfService notyf)
        {
            _announcementRepository = announcementRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _announcementRepository.Where(a => true).OrderByDescending(a => a.Created).ToListAsync();
            return View(_mapper.Map<List<AnnouncementModel>>(list));
        }

        public IActionResult Add()
        {
            return View(new AnnouncementModel { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AnnouncementModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var announcement = _mapper.Map<Announcement>(model);
            announcement.Id = 0;
            announcement.Created = DateTime.Now;
            announcement.Updated = DateTime.Now;
            await _announcementRepository.AddAsync(announcement);
            _notyf.Success("Duyuru Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var announcement = await _announcementRepository.GetByIdAsync(id);
            if (announcement == null) return NotFound();
            return View(_mapper.Map<AnnouncementModel>(announcement));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(AnnouncementModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var announcement = await _announcementRepository.GetByIdAsync(model.Id);
            if (announcement == null) return NotFound();
            announcement.Title = model.Title;
            announcement.Content = model.Content;
            announcement.IsActive = model.IsActive;
            announcement.Updated = DateTime.Now;
            await _announcementRepository.UpdateAsync(announcement);
            _notyf.Success("Duyuru Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var announcement = await _announcementRepository.GetByIdAsync(id);
            if (announcement == null) return NotFound();
            return View(_mapper.Map<AnnouncementModel>(announcement));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(AnnouncementModel model)
        {
            await _announcementRepository.DeleteAsync(model.Id);
            _notyf.Success("Duyuru Silindi.");
            return RedirectToAction("Index");
        }
    }
}
