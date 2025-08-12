//using CMS.DataEngine;
//using CMS.Websites.Routing;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace Hyatt.Repository
//{
//    public class StateRepository
//    {
//        private readonly IInfoProvider<StateSettingsKeyInfo> stateSettingKeyInfoProvider;
//        private readonly IInfoProvider<StateChannelSettingInfo> stateChannelSettingsInfoProvider;
//        private readonly IWebsiteChannelContext websiteChannelContext;

//        public StateRepository(
//            IInfoProvider<StateSettingsKeyInfo> stateSettingKeyInfoProvider,
//            IInfoProvider<StateChannelSettingInfo> stateChannelSettingsInfoProvider,
//            IWebsiteChannelContext websiteChannelContext)
//        {
//            this.stateSettingKeyInfoProvider = stateSettingKeyInfoProvider;
//            this.stateChannelSettingsInfoProvider = stateChannelSettingsInfoProvider;
//            this.websiteChannelContext = websiteChannelContext;
//        }

//        public async Task<IEnumerable<StateSettingsKeyInfo>> GetStatesAsync()
//        {
//            int currentChannelID = websiteChannelContext.WebsiteChannelID;

//            var stateChannelSettingIds = stateChannelSettingsInfoProvider
//                .Get()
//                .WhereEquals(nameof(StateChannelSettingInfo.StateChannelSettingId), currentChannelID)
//                .AsSingleColumn(nameof(StateChannelSettingInfo.StateChannelSettingId));

//            var states = await stateSettingKeyInfoProvider
//                .Get()
//                .GetEnumerableTypedResultAsync();

//            return states;
//        }
//    }
//}


/*Note* It can be an alternative for State Setup : Please check the structure :> Models/State/... */