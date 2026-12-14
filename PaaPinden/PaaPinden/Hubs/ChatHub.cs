using Microsoft.AspNetCore.SignalR;

namespace PaaPinden.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string senderId, string receiverId)
        {
            await Clients.All.SendAsync("ReceiveMessage", senderId, receiverId);
        }


    }
}
