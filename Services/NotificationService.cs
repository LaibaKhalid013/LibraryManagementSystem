using Microsoft.AspNetCore.SignalR;
using LibraryManagementSystem.Hubs;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<LibraryHub> _hubContext;

        public NotificationService(IHubContext<LibraryHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyBookAdded(string title, string author)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveLibraryNotification",
                "📚 New Book Added",
                $"'{title}' by {author} has been added to the library.",
                "success");
        }

        public async Task NotifyBookDeleted(string title)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveLibraryNotification",
                "🗑️ Book Removed",
                $"'{title}' has been removed from the library.",
                "warning");
        }

        public async Task NotifyBookUpdated(string title)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveLibraryNotification",
                "📝 Book Updated",
                $"'{title}' has been updated.",
                "info");
        }

        public async Task NotifyBookIssued(string bookTitle)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveLibraryNotification",
                "📖 Book Borrowed",
                $"'{bookTitle}' has been borrowed from the library.",
                "success");
        }

        public async Task NotifyBookReturned(string bookTitle)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveLibraryNotification",
                "📘 Book Returned",
                $"'{bookTitle}' has been returned to the library.",
                "info");
        }

        public async Task SendToUser(string userId, string message, string type = "info")
        {
            await _hubContext.Clients.User(userId).SendAsync("ReceiveUserNotification",
                "Library Notification",
                message,
                type);
        }
    }
}