using EgitimPortali.Models;

namespace EgitimPortali.Repositories
{
    public class ContactMessageRepository : GenericRepository<ContactMessage>
    {
        public ContactMessageRepository(AppDbContext context) : base(context)
        {
        }
    }
}
