using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories
{
    public class EnrollmentRepository : GenericRepository<Enrollment>
    {
        public EnrollmentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Enrollment> GetAsync(int userId, int courseId)
        {
            return await _dbSet.FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);
        }

        // Kullanıcının kayıtlı olduğu kurslar
        public async Task<List<Enrollment>> GetByUserAsync(int userId)
        {
            return await _dbSet
                .Include(e => e.Course).ThenInclude(c => c.Category)
                .Include(e => e.Course).ThenInclude(c => c.Instructor)
                .Include(e => e.Course).ThenInclude(c => c.Lessons)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.Created)
                .AsSplitQuery()
                .ToListAsync();
        }

        // Yönetim paneli için son kayıtlar
        public async Task<List<Enrollment>> GetLastAsync(int count, int? instructorId = null)
        {
            var query = _dbSet.Include(e => e.User).Include(e => e.Course).AsQueryable();
            if (instructorId.HasValue)
                query = query.Where(e => e.Course.InstructorId == instructorId.Value);
            return await query.OrderByDescending(e => e.Created).Take(count).ToListAsync();
        }
    }
}
