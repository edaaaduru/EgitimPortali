using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories
{
    public class ReviewRepository : GenericRepository<Review>
    {
        public ReviewRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Review>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Course)
                .OrderBy(r => r.IsActive)
                .ThenByDescending(r => r.Created)
                .ToListAsync();
        }
    }
}
