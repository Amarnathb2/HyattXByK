using CMS.DataEngine;
using Microsoft.Extensions.Options;
using System.Linq;

namespace Hyatt.Models.EmailNotifications
{
    public class EmailNotificationOptionsSetup : IConfigureOptions<EmailNotificationOptions>
    {
        // Settings key code names of the two email notification settings.
        private const string FROM_ADDRESS_SETTINGS_KEY = "EmailNotificationFromAddress";
        private const string TO_ADDRESSES_SETTINGS_KEY = "EmailNotificationToAddresses";

        // Provide access to the objects of GlobalSettingsKeyInfo class using the generic IInfo provider and dependency injection.
        private readonly IInfoProvider<GlobalSettingsKeyInfo> globalSettingsKeyInfoProvider;

        public EmailNotificationOptionsSetup(IInfoProvider<GlobalSettingsKeyInfo> globalSettingsKeyInfoProvider)
        {
            this.globalSettingsKeyInfoProvider = globalSettingsKeyInfoProvider;
        }

        // Implement the Configure method of the IConfigureOptions interface.
        public void Configure(EmailNotificationOptions options)
        {
            // Retrieve GlobalSettingsKeyInfo objects
            // with a 'EmailNotificationFromAddress' or 'EmailNotificationToAddresses' code name
            // using ObjectQuery API.
            var emailSettings = globalSettingsKeyInfoProvider.Get()
                .WhereEquals(nameof(GlobalSettingsKeyInfo.GlobalSettingsKeyName), FROM_ADDRESS_SETTINGS_KEY)
                .Or()
                .WhereEquals(nameof(GlobalSettingsKeyInfo.GlobalSettingsKeyName), TO_ADDRESSES_SETTINGS_KEY)
                .GetEnumerableTypedResult();

            // Filter out sender address and recipient addresses and store them in variables respectively.
            var fromAddress = emailSettings.FirstOrDefault(s => s.GlobalSettingsKeyName == FROM_ADDRESS_SETTINGS_KEY);
            var toAddresses = emailSettings.FirstOrDefault(s => s.GlobalSettingsKeyName == TO_ADDRESSES_SETTINGS_KEY);

            // Populate the EmailNotificationOptions model.
            options.SenderAddress = fromAddress?.GlobalSettingsKeyValue ?? string.Empty;
            options.RecipientAddresses = toAddresses?.GlobalSettingsKeyValue ?? string.Empty;
        }
    }
}