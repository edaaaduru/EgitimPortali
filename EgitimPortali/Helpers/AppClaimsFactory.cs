using System.Security.Claims;
using EgitimPortali.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace EgitimPortali.Helpers
{
    // Identity oturum açarken Cookie'ye yazılacak Claim'leri üretir.
    // Id, kullanıcı adı ve roller Identity tarafından otomatik eklenir;
    // burada ek olarak Ad Soyad ve Fotoğraf bilgisini ekliyoruz.
    public class AppClaimsFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public AppClaimsFactory(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,
            IOptions<IdentityOptions> options) : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("FullName", user.FullName ?? user.UserName));
            identity.AddClaim(new Claim("PhotoUrl", user.PhotoUrl ?? "no-img.png"));
            return identity;
        }
    }
}
