using Microsoft.AspNetCore.SignalR;

namespace CoreAngular.Server.SignalRHub
{
    public class NotificationHub : Hub
    {
        // You can add server-to-client methods here
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}