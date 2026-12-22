using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EgitimPortali.Hubs
{
    // Yönetim paneli için SignalR Hub'ı
    // Sadece Admin ve Eğitmen rolündekiler bağlanabilir.
    // Controller'lar IHubContext<AdminHub> ile bu Hub'a bağlı olanlara anlık bildirim gönderir.
    [Authorize(Roles = "Admin,Egitmen")]
    public class AdminHub : Hub
    {
        public const string AdminGroup = "Admins";

        // Panelde o an bağlı olan kullanıcı sayısı
        private static int _onlineCount;

        public override async Task OnConnectedAsync()
        {
            // Yöneticiler "Admins" grubuna eklenir; genel bildirimler bu gruba gider
            if (Context.User.IsInRole("Admin"))
                await Groups.AddToGroupAsync(Context.ConnectionId, AdminGroup);

            var count = Interlocked.Increment(ref _onlineCount);
            await Clients.All.SendAsync("onOnlineCount", count);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var count = Interlocked.Decrement(ref _onlineCount);
            await Clients.All.SendAsync("onOnlineCount", count);
            await base.OnDisconnectedAsync(exception);
        }
    }
}
