using System.Threading.Tasks;

namespace Hyatt.Models.EmailNotifications
{
    public interface IEmailNotificationService
    {
        Task SendEmailAsync(string subject, string message);
    }
}
