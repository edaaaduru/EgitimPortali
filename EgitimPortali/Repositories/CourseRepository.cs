using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories
{
    public class CourseRepository : GenericRepository<Course>
    {
        public CourseRepository(AppDbContext context) : base(context)
        {
        }

        // Listeleme için kategori, eğitmen, ders, kayıt ve yorum bilgileriyle birlikte
        public IQueryable<Course> GetWithDetails()
        {
            return _dbSet
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .Include(c => c.Reviews)
                .AsSplitQuery();
        }

        // Detay sayfası için kursu alan ve yorum yapan kullanıcılar da dahil
        public async Task<Course> GetDetailAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments).ThenInclude(e => e.User)
                .Include(c => c.Reviews).ThenInclude(r => r.User)
                .AsSplitQuery()
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
