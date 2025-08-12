using CMS.ContentEngine;
using CMS.DataEngine;
using Hyatt.Admin.ProjectSettings;
using Hyatt.Admin.ProjectSettings.WebChannelSettings;
using Hyatt.Admin.Resources;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[assembly: UIPage(
    parentType: typeof(ProjectSettingsApplication),
    slug: "channel-settings",
    uiPageType: typeof(WebChannelSettingsListingPage),
    name: "Channel settings",
    templateName: TemplateNames.LISTING,
    order: 0)]
namespace Hyatt.Admin.ProjectSettings.WebChannelSettings
{
    public class WebChannelSettingsListingPage : ListingPage
    {
        private readonly IInfoProvider<ChannelInfo> channelInfoProvider;
        private readonly IInfoProvider<WebChannelSettingsInfo> webChannelSettingsInfoProvider;
        private readonly IInfoProvider<SeoSettingsInfo> seoSettingsInfoProvider;
        private readonly IStringLocalizer<SharedResources> stringLocalizer;

        protected override string ObjectType => WebChannelSettingsInfo.OBJECT_TYPE;

        public WebChannelSettingsListingPage(
            IInfoProvider<ChannelInfo> channelInfoProvider,
            IInfoProvider<WebChannelSettingsInfo> webChannelSettingsInfoProvider,
            IInfoProvider<SeoSettingsInfo> seoSettingsInfoProvider,
            IStringLocalizer<SharedResources> stringLocalizer) : base()
        {
            this.channelInfoProvider = channelInfoProvider;
            this.webChannelSettingsInfoProvider = webChannelSettingsInfoProvider;
            this.seoSettingsInfoProvider = seoSettingsInfoProvider;
            this.stringLocalizer = stringLocalizer;

            EnsureSettingsListData();
        }
        //Creates necessary settings objects if they do not exist, and ensures proper channel names.
        private void EnsureSettingsListData()
        {
            var channels = channelInfoProvider.Get();
            var webChannelSettings = webChannelSettingsInfoProvider.Get().ToList();
            var seoSettings = seoSettingsInfoProvider.Get().ToList();

            foreach (var channel in channels)
            {
                var currentChannelSettings = webChannelSettings.Where(setting => setting.WebChannelSettingsChannelID.Equals(channel.ChannelID)).ToList();

                EnsureChannelSetting(currentChannelSettings, channel);

                var currentChannelSetting = currentChannelSettings.FirstOrDefault();

                EnsureChannelSettingDisplayName(channel, currentChannelSetting);

                EnsureSeoSettings(currentChannelSetting, seoSettings);
            }
        }
        //Creates a new WebChannelSettingsInfo for the provided channel if none exists.
        private void EnsureChannelSetting(List<WebChannelSettingsInfo> currentChannelSettings, ChannelInfo channel)
        {
            if (currentChannelSettings.Count() == 0)
            {
                var newSetting = new WebChannelSettingsInfo
                {
                    WebChannelSettingsChannelID = channel.ChannelID,
                    WebChannelSettingsChannelDisplayName = channel.ChannelDisplayName,
                };
                webChannelSettingsInfoProvider.Set(newSetting);
                currentChannelSettings.Add(newSetting);
            }
        }

        //Updates display name of provided WebChannelSettingsInfo to match its channel if they are different.
        private void EnsureChannelSettingDisplayName(ChannelInfo channel, WebChannelSettingsInfo? currentChannelSetting)
        {
            if (currentChannelSetting != null && !channel.ChannelDisplayName.Equals(currentChannelSetting.WebChannelSettingsChannelDisplayName))
            {
                currentChannelSetting.WebChannelSettingsChannelDisplayName = channel.ChannelDisplayName;
                webChannelSettingsInfoProvider.Set(currentChannelSetting);
            }
        }
        //Creates a new SeoSettingsInfo object for the provided WebChannelSettingsInfoif none exists.
        private void EnsureSeoSettings(WebChannelSettingsInfo? currentChannelSetting, IEnumerable<SeoSettingsInfo> seoSettings)
        {
            int? webChannelSettingsId = currentChannelSetting?.WebChannelSettingsID;

            var currentSeoSettings = seoSettings
                .Where(setting => setting.SeoSettingsWebChannelSettingID == webChannelSettingsId).ToList();

            if (currentSeoSettings.Count() == 0 && webChannelSettingsId != null)
            {
                var newSeoSetting = new SeoSettingsInfo
                {
                    SeoSettingsWebChannelSettingID = (int)webChannelSettingsId,
                    SeoSettingsRobots = string.Empty,
                };

                seoSettingsInfoProvider.Set(newSeoSetting);
            }
        }
        public override async Task ConfigurePage()
        {
            PageConfiguration.ColumnConfigurations
                         .AddColumn(nameof(
                            WebChannelSettingsInfo.WebChannelSettingsChannelDisplayName), stringLocalizer["Channel"]);

            PageConfiguration.AddEditRowAction<WebChannelSettingsEditSection>();

            await base.ConfigurePage();
        }
    }
}
