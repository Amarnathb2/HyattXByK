using CMS.DataEngine;
using CMS.Websites.Routing;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hyatt.Models
{
    public class StateSetup : IConfigureOptions<StateViewModel>, IStateService
    {
        private readonly IInfoProvider<StateSettingsKeyInfo> stateSettingKeyInfoProvider;
        private readonly IInfoProvider<StateChannelSettingInfo> stateChannelSettingsInfoProvider;
        private readonly IWebsiteChannelContext websiteChannelContext;

        public StateSetup(
            IInfoProvider<StateSettingsKeyInfo> stateSettingKeyInfoProvider,
            IInfoProvider<StateChannelSettingInfo> stateChannelSettingsInfoProvider,
            IWebsiteChannelContext websiteChannelContext)
        {
            this.stateSettingKeyInfoProvider = stateSettingKeyInfoProvider;
            this.stateChannelSettingsInfoProvider = stateChannelSettingsInfoProvider;
            this.websiteChannelContext = websiteChannelContext;
        }

        public void Configure(StateViewModel svm)
        {
            svm.States = GetAllStatesAsync().GetAwaiter().GetResult();
        }

        public async Task<List<StateItem>> GetAllStatesAsync()
        {
            var states = await GetStatesAsync();

            return states.Select(c => new StateItem
            {
                StateDisplayName = c.StateDisplayName,
                StateName = c.StateName,
                StateCode = c.StateCode,
                CountryID = c.CountryID,
            }).ToList();
        }

        public async Task<IEnumerable<StateSettingsKeyInfo>> GetStatesAsync()
        {
            int currentChannelID = websiteChannelContext.WebsiteChannelID;

            var stateChannelSettingIds = stateChannelSettingsInfoProvider
                .Get()
                .WhereEquals(nameof(StateChannelSettingInfo.StateChannelSettingId), currentChannelID)
                .AsSingleColumn(nameof(StateChannelSettingInfo.StateChannelSettingId));

            var states = await stateSettingKeyInfoProvider
                .Get()
                .GetEnumerableTypedResultAsync();

            return states;
        }
    }
}
