using System.Security.Claims;
using EgitimPortali.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EgitimPortali.Helpers
{
    public static class AuthHelper
    {
        // Kullanıcı bilgilerini Claim olarak Cookie'ye yazar (oturum açar)
        public static async Task SignInAsync(HttpContext httpContext, User user, bool isPersistent)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserName", user.UserName),
                new Claim("PhotoUrl", user.PhotoUrl ?? "no-img.png"),
                new Claim("Email", user.Email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var properties = new AuthenticationProperties
            {
                AllowRefresh = true,
                IsPersistent = isPersistent
            };

            await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);
        }

        // Oturumdaki kullanıcının Id'si (oturum yoksa 0)
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(id, out var result) ? result : 0;
        }

        public static string GetPhotoUrl(this ClaimsPrincipal user)
        {
            return user.FindFirst("PhotoUrl")?.Value ?? "no-img.png";
        }
    }
}
