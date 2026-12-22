using Microsoft.AspNetCore.SignalR;

namespace EgitimPortali.Hubs
{
    // Controller'lardan Hub'a mesaj göndermeyi kolaylaştıran yardımcı metotlar
    public static class AdminHubExtensions
    {
        // Yöneticilere (Admins grubu) anlık bildirim gönderir
        // İstemci tarafında "onNotification" olayı ile karşılanır
        public static Task NotifyAdminsAsync(this IHubContext<AdminHub> hub, string message, string icon, string color)
        {
            return hub.Clients.Group(AdminHub.AdminGroup).SendAsync("onNotification", new
            {
                message,
                icon,
                color,
                time = DateTime.Now.ToString("HH:mm")
            });
        }

        // Belirli bir kullanıcıya (ör. kursun eğitmenine) anlık bildirim gönderir
        public static Task NotifyUserAsync(this IHubContext<AdminHub> hub, int userId, string message, string icon, string color)
        {
            return hub.Clients.User(userId.ToString()).SendAsync("onNotification", new
            {
                message,
                icon,
                color,
                time = DateTime.Now.ToString("HH:mm")
            });
        }

        // Dashboard'daki bir sayacı günceller (ör. "userCount", 12)
        // İstemci tarafında "onCountUpdate" olayı ile karşılanır
        public static Task UpdateCountAsync(this IHubContext<AdminHub> hub, string key, int value)
        {
            return hub.Clients.Group(AdminHub.AdminGroup).SendAsync("onCountUpdate", key, value);
        }
    }
}
