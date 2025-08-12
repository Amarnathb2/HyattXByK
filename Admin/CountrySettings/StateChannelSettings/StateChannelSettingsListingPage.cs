using CMS.ContentEngine;
using CMS.DataEngine;
using Hyatt.Admin.CountrySettings;
using Hyatt.Admin.CountrySettings.StateChannelSettings;
using Hyatt.Admin.Resources;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(CountrySettingsApplications),
    slug: "state-channel-settings",
    uiPageType: typeof(StateChannelSettingsListingPage),
    name: "State Channel settings",
    templateName: TemplateNames.LISTING,
    order: 0)]
namespace Hyatt.Admin.CountrySettings.StateChannelSettings
{
    public class StateChannelSettingsListingPage : ListingPage
    {
        private readonly IInfoProvider<ChannelInfo> channelInfoProvider;
        private readonly IInfoProvider<StateChannelSettingInfo> stateChannelSettingInfoProvider;
        private readonly IStringLocalizer<SharedResources> stringLocalizer;

        protected override string ObjectType => StateChannelSettingInfo.OBJECT_TYPE;

        public StateChannelSettingsListingPage(IInfoProvider<ChannelInfo> channelInfoProvider,
            IInfoProvider<StateChannelSettingInfo> stateChannelSettingInfoProvider,
            IStringLocalizer<SharedResources> stringLocalizer) : base()
        {
            this.channelInfoProvider = channelInfoProvider;
            this.stateChannelSettingInfoProvider = stateChannelSettingInfoProvider;
            this.stringLocalizer = stringLocalizer;
            EnsureSettingsListData();
        }

        //Creates necessary settings objects if they do not exist, and ensures proper channel names.
        private void EnsureSettingsListData()
        {
            var channels = channelInfoProvider.Get();
            var stateChannelSettings = stateChannelSettingInfoProvider.Get().ToList();

            foreach (var channel in channels)
            {
                var currentChannelSettings = stateChannelSettings.Where(setting => setting.StateChannelSettingId.Equals(channel.ChannelID)).ToList();

                EnsureChannelSetting(currentChannelSettings, channel);

                var currentChannelSetting = currentChannelSettings.FirstOrDefault();

                EnsureChannelSettingDisplayName(channel, currentChannelSetting);

            }
        }
        //Creates a new StateChannelSettingInfo for the provided channel if none exists.
        private void EnsureChannelSetting(List<StateChannelSettingInfo> currentChannelSettings, ChannelInfo channel)
        {
            if (currentChannelSettings.Count() == 0)
            {
                var newSetting = new StateChannelSettingInfo
                {
                    StateChannelSettingId = channel.ChannelID,
                    StateChannelSettingDisplayName = channel.ChannelDisplayName,
                };
                stateChannelSettingInfoProvider.Set(newSetting);
                currentChannelSettings.Add(newSetting);
            }
        }

        //Updates display name of provided WebChannelSettingsInfo to match its channel if they are different.
        private void EnsureChannelSettingDisplayName(ChannelInfo channel, StateChannelSettingInfo? currentChannelSetting)
        {
            if (currentChannelSetting != null && !channel.ChannelDisplayName.Equals(currentChannelSetting.StateChannelSettingDisplayName))
            {
                currentChannelSetting.StateChannelSettingDisplayName = channel.ChannelDisplayName;
                stateChannelSettingInfoProvider.Set(currentChannelSetting);
            }
        }

        public override async Task ConfigurePage()
        {
            PageConfiguration.ColumnConfigurations
                         .AddColumn(nameof(
                            StateChannelSettingInfo.StateChannelSettingDisplayName), stringLocalizer["StateChannel"]);

            PageConfiguration.AddEditRowAction<StateChannelSettingsEditSection>();

            await base.ConfigurePage();
        }
    }
}
