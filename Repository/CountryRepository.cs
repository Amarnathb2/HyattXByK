//using CMS.DataEngine;
//using CMS.Websites.Routing;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace Hyatt.Repository
//{
//    public class CountryRepository
//    {
//        private readonly IInfoProvider<CountryStateSettingsKeyInfo> countryStateSettingInfoProvider;
//        private readonly IWebsiteChannelContext websiteChannelContext;

//        public CountryRepository(
//            IInfoProvider<CountryStateSettingsKeyInfo> countryStateSettingInfoProvider,
//            IWebsiteChannelContext websiteChannelContext)
//        {
//            this.countryStateSettingInfoProvider = countryStateSettingInfoProvider;
//            this.websiteChannelContext = websiteChannelContext;
//        }

//        public async Task<IEnumerable<CountryStateSettingsKeyInfo>> GetCountryAsync()
//        {
//            var country = await countryStateSettingInfoProvider
//                .Get()
//                .GetEnumerableTypedResultAsync();

//            return country;
//        }

//    }
//}

/*Note* It can be an alternative for Country Setup : Please check the structure :> Models/Country/... */
