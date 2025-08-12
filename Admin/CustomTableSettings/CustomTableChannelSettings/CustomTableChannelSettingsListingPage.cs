using CMS.ContentEngine;
using CMS.DataEngine;
using Hyatt.Admin.CustomTableSettings;
using Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings;
using Hyatt.Admin.Resources;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(CustomTableSettingsApplications),
    slug: "customtable-channel-settings",
    uiPageType: typeof(CustomTableChannelSettingsListingPage),
    name: "CustomTable Channel settings",
    templateName: TemplateNames.LISTING,
    order: 0)]
namespace Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings
{
    public class CustomTableChannelSettingsListingPage : ListingPage
    {
        private readonly IInfoProvider<ChannelInfo> channelInfoProvider;
        private readonly IInfoProvider<CustomTableChannelSettingsInfo> customTableChannelSettingInfoProvider;
        private readonly IStringLocalizer<SharedResources> stringLocalizer;

        protected override string ObjectType => CustomTableChannelSettingsInfo.OBJECT_TYPE;

        public CustomTableChannelSettingsListingPage(IInfoProvider<ChannelInfo> channelInfoProvider,
            IInfoProvider<CustomTableChannelSettingsInfo> customTableChannelSettingInfoProvider,
            IStringLocalizer<SharedResources> stringLocalizer) : base()
        {
            this.channelInfoProvider = channelInfoProvider;
            this.customTableChannelSettingInfoProvider = customTableChannelSettingInfoProvider;
            this.stringLocalizer = stringLocalizer;
            EnsureSettingsListData();
        }

        //Creates necessary settings objects if they do not exist, and ensures proper channel names.
        private void EnsureSettingsListData()
        {
            var channels = channelInfoProvider.Get();
            var customTableChannelSettings = customTableChannelSettingInfoProvider.Get().ToList();

            foreach (var channel in channels)
            {
                var currentChannelSettings = customTableChannelSettings.Where(setting => setting.CustomTableChannelSettingsUId.Equals(channel.ChannelID)).ToList();

                EnsureChannelSetting(currentChannelSettings, channel);

                var currentChannelSetting = currentChannelSettings.FirstOrDefault();

                EnsureChannelSettingDisplayName(channel, currentChannelSetting);

            }
        }
        //Creates a new StateChannelSettingInfo for the provided channel if none exists.
        private void EnsureChannelSetting(List<CustomTableChannelSettingsInfo> currentChannelSettings, ChannelInfo channel)
        {
            if (currentChannelSettings.Count() == 0)
            {
                var newSetting = new CustomTableChannelSettingsInfo
                {
                    CustomTableChannelSettingsUId = channel.ChannelID,
                    CustomTableChannelSettingsDisplayName = channel.ChannelDisplayName,
                };
                customTableChannelSettingInfoProvider.Set(newSetting);
                currentChannelSettings.Add(newSetting);
            }
        }

        //Updates display name of provided WebChannelSettingsInfo to match its channel if they are different.
        private void EnsureChannelSettingDisplayName(ChannelInfo channel, CustomTableChannelSettingsInfo? currentChannelSetting)
        {
            if (currentChannelSetting != null && !channel.ChannelDisplayName.Equals(currentChannelSetting.CustomTableChannelSettingsDisplayName))
            {
                currentChannelSetting.CustomTableChannelSettingsDisplayName = channel.ChannelDisplayName;
                customTableChannelSettingInfoProvider.Set(currentChannelSetting);
            }
        }

        public override async Task ConfigurePage()
        {
            PageConfiguration.ColumnConfigurations
                         .AddColumn(nameof(
                            CustomTableChannelSettingsInfo.CustomTableChannelSettingsDisplayName), stringLocalizer["CustomTableChannel"]);

            PageConfiguration.AddEditRowAction<CustomTableChannelSettingsEditSection>();

            await base.ConfigurePage();
        }
    }
}
