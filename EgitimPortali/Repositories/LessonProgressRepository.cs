using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories
{
    public class LessonProgressRepository : GenericRepository<LessonProgress>
    {
        public LessonProgressRepository(AppDbContext context) : base(context)
        {
        }

        // Kullanıcının bir kursta tamamladığı aktif derslerin Id'leri
        public async Task<List<int>> GetCompletedLessonIdsAsync(int userId, int courseId)
        {
            return await _dbSet
                .Where(p => p.UserId == userId && p.Lesson.CourseId == courseId && p.Lesson.IsActive)
                .Select(p => p.LessonId)
                .ToListAsync();
        }

        // Kurs ilerleme yüzdesi (0 - 100)
        public async Task<int> CalculateProgressAsync(int userId, int courseId)
        {
            var total = await _context.Lessons.CountAsync(l => l.CourseId == courseId && l.IsActive);
            if (total == 0) return 0;
            var completed = (await GetCompletedLessonIdsAsync(userId, courseId)).Count;
            return (int)Math.Round(completed * 100.0 / total);
        }
    }
}
