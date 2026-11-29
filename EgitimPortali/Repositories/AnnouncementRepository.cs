using EgitimPortali.Models;

namespace EgitimPortali.Repositories
{
    public class AnnouncementRepository : GenericRepository<Announcement>
    {
        public AnnouncementRepository(AppDbContext context) : base(context)
        {
        }
    }
}
