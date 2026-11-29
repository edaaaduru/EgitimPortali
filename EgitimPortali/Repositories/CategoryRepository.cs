using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories
{
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        // Kategorileri kurslarıyla birlikte getirir (kurs sayısı için)
        public async Task<List<Category>> GetAllWithCoursesAsync()
        {
            return await _dbSet.Include(c => c.Courses).OrderBy(c => c.Name).ToListAsync();
        }
    }
}
