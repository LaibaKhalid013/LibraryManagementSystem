using System.Threading.Tasks;

namespace LibraryManagementSystem.Services
{
    public interface INotificationService
    {
        Task NotifyBookAdded(string title, string author);
        Task NotifyBookDeleted(string title);
        Task NotifyBookUpdated(string title);
        Task NotifyBookIssued(string bookTitle);
        Task NotifyBookReturned(string bookTitle);
        Task SendToUser(string userId, string message, string type = "info");
    }
}