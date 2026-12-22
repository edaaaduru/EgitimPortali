using EgitimPortali.Models;

namespace EgitimPortali.Repositories
{
    // Identity kullanıcıları (AspNetUsers) için listeleme ve sayma işlemleri
    // Ekleme, parola ve rol işlemleri UserManager ile yapılır
    public class UserRepository : GenericRepository<AppUser>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }
    }
}
