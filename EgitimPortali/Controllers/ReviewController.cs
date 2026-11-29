using AutoMapper;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers
{
    // Yönetim paneli - Yorum onaylama (AJAX ile çalışır)
    [Authorize(Roles = "Admin")]
    public class ReviewController : Controller
    {
        private readonly ReviewRepository _reviewRepository;
        private readonly IMapper _mapper;

        public ReviewController(ReviewRepository reviewRepository, IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _reviewRepository.GetAllWithDetailsAsync();
            return View(_mapper.Map<List<ReviewModel>>(reviews));
        }

        // AJAX: Yorumu onayla / onayı kaldır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleApprove(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
                return Json(new ResultModel { Status = false, Message = "Yorum bulunamadı!" });

            review.IsActive = !review.IsActive;
            review.Updated = DateTime.Now;
            await _reviewRepository.UpdateAsync(review);

            return Json(new
            {
                status = true,
                isActive = review.IsActive,
                message = review.IsActive ? "Yorum onaylandı ve yayına alındı." : "Yorumun onayı kaldırıldı."
            });
        }

        // AJAX: Yorumu sil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
                return Json(new ResultModel { Status = false, Message = "Yorum bulunamadı!" });

            await _reviewRepository.DeleteAsync(id);
            return Json(new ResultModel { Status = true, Message = "Yorum silindi." });
        }
    }
}
