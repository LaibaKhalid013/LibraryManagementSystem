using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Hubs
{
    public class LibraryHub : Hub
    {
        // Notify all connected clients about library activities
        public async Task SendLibraryNotification(string title, string message, string type = "info")
        {
            await Clients.All.SendAsync("ReceiveLibraryNotification", title, message, type);
        }

        public async Task SendUserNotification(string userId, string title, string message, string type = "info")
        {
            await Clients.User(userId).SendAsync("ReceiveUserNotification", title, message, type);
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}