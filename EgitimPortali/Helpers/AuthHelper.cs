using System.Security.Claims;

namespace EgitimPortali.Helpers
{
    // Oturumdaki kullanıcının bilgilerini Cookie'deki Claim'lerden okuyan yardımcı metotlar
    public static class AuthHelper
    {
        // Oturumdaki kullanıcının Id'si (oturum yoksa 0)
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(id, out var result) ? result : 0;
        }

        public static string GetFullName(this ClaimsPrincipal user)
        {
            return user.FindFirst("FullName")?.Value ?? user.Identity?.Name;
        }

        public static string GetPhotoUrl(this ClaimsPrincipal user)
        {
            return user.FindFirst("PhotoUrl")?.Value ?? "no-img.png";
        }

        // Rol adlarının Türkçe karşılığı
        public static string RoleText(string role) => role switch
        {
            "Admin" => "Yönetici",
            "Egitmen" => "Eğitmen",
            "Uye" => "Üye",
            _ => role
        };
    }
}
