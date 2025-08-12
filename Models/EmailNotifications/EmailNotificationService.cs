using CMS.EmailEngine;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace Hyatt.Models.EmailNotifications
{
    public class EmailNotificationService : IEmailNotificationService
    {
        private readonly IEmailService emailService;

        // Use DI to access your configuration options
        private readonly IOptionsMonitor<EmailNotificationOptions> emailNotificationOptions;
        private readonly IOptionsMonitorCache<EmailNotificationOptions> emailNotificationOptionsCache;

        public EmailNotificationService(IEmailService emailService,
            IOptionsMonitor<EmailNotificationOptions> emailNotificationOptions,
            IOptionsMonitorCache<EmailNotificationOptions> emailNotificationOptionsCache)
        {
            this.emailService = emailService;
            this.emailNotificationOptions = emailNotificationOptions;
            this.emailNotificationOptionsCache = emailNotificationOptionsCache;
        }

        public async Task SendEmailAsync(string subject, string message)
        {
            // Clear the options cache to ensure we always get the latest data when settings have changed.
            emailNotificationOptionsCache.Clear();

            var msg = new EmailMessage()
            {
                // Assign the email sender based on the configuration.
                From = emailNotificationOptions.CurrentValue.SenderAddress,

                // Assign email recipients based on the configuration.
                Recipients = emailNotificationOptions.CurrentValue.RecipientAddresses,

                Priority = EmailPriorityEnum.Normal,

                Subject = subject,

                Body = message,
            };
            await emailService.SendEmail(msg);
        }
    }
}
