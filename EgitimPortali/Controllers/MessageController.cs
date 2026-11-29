using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers
{
    // Yönetim paneli - İletişim formundan gelen mesajlar
    [Authorize(Roles = "Admin")]
    public class MessageController : Controller
    {
        private readonly ContactMessageRepository _messageRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public MessageController(ContactMessageRepository messageRepository, IMapper mapper, INotyfService notyf)
        {
            _messageRepository = messageRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _messageRepository.Where(m => true)
                .OrderBy(m => m.IsRead).ThenByDescending(m => m.Created).ToListAsync();
            return View(_mapper.Map<List<ContactMessageModel>>(messages));
        }

        public async Task<IActionResult> Detail(int id)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            if (message == null) return NotFound();

            if (!message.IsRead)
            {
                message.IsRead = true;
                message.Updated = DateTime.Now;
                await _messageRepository.UpdateAsync(message);
            }
            return View(_mapper.Map<ContactMessageModel>(message));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _messageRepository.DeleteAsync(id);
            _notyf.Success("Mesaj Silindi.");
            return RedirectToAction("Index");
        }
    }
}
