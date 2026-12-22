using Microsoft.AspNetCore.Identity;

namespace EgitimPortali.Models
{
    // ASP.NET Identity rolü (AspNetRoles tablosu)
    public class AppRole : IdentityRole<int>
    {
        public string Description { get; set; }
    }
}
