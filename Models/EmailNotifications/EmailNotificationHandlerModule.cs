using CMS;
using CMS.Core;
using CMS.DataEngine;
using CMS.Membership;
using Hyatt.Models.EmailNotifications;
using Microsoft.Extensions.DependencyInjection;
[assembly: RegisterModule(typeof(EmailNotificationHandlerModule))]
namespace Hyatt.Models.EmailNotifications
{
    public class EmailNotificationHandlerModule : Module
    {

        private IEmailNotificationService? emailNotificationService;

        public EmailNotificationHandlerModule() : base("EmailNotificationHandler")
        { }

        // Initialization code that is executed when the application starts.
        protected override void OnInit(ModuleInitParameters parameters)
        {
            base.OnInit();

            emailNotificationService = parameters.Services.GetRequiredService<IEmailNotificationService>();

            // Assign a handler to the Insert.After event for the UserInfo class.
            // This event occurs after a new user object is created.
            UserInfo.TYPEINFO.Events.Insert.After += User_InsertAfter;
        }

        private void User_InsertAfter(object? sender, ObjectEventArgs e)
        {
            if (e.Object is not UserInfo user)
            {
                return;
            }

            // Send the email using our Email notification service.
            emailNotificationService?.SendEmailAsync($"New user created ({user.Email})", $"New user inserted with ID {user.UserID}, email {user.Email}, guid {user.UserGUID}");
        }
    }
}
