using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories
{
    public class LessonRepository : GenericRepository<Lesson>
    {
        public LessonRepository(AppDbContext context) : base(context)
        {
        }

        // Kursun derslerini sıra numarasına göre getirir
        public async Task<List<Lesson>> GetByCourseAsync(int courseId, bool onlyActive = false)
        {
            var query = _dbSet.Include(l => l.Course).Where(l => l.CourseId == courseId);
            if (onlyActive)
                query = query.Where(l => l.IsActive);
            return await query.OrderBy(l => l.OrderNo).ToListAsync();
        }
    }
}
