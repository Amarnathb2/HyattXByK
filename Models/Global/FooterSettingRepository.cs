using CMS.ContentEngine;
using CMS.Helpers;
using CMS.Websites;
using CMS.Websites.Routing;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hyatt.Models
{
    public class FooterSettingRepository : ContentRepositoryBase
    {
        private readonly IContentQueryExecutor executor;
        private readonly IWebsiteChannelContext websiteChannelContext;
        public FooterSettingRepository(IWebsiteChannelContext websiteChannelContext, IContentQueryExecutor executor, IProgressiveCache cache)
            : base(websiteChannelContext, executor, cache)
        {
            this.websiteChannelContext = websiteChannelContext;
            this.executor = executor;
        }

        public async Task<IEnumerable<FooterSettings>> GetFooterItem(string languageName)
        {
            var builder = new ContentItemQueryBuilder()
                .ForContentType(FooterSettings.CONTENT_TYPE_NAME, config => config
                .ForWebsite(websiteChannelName: WebsiteChannelContext.WebsiteChannelName)).InLanguage(languageName);

            return await executor.GetMappedResult<FooterSettings>(builder);
        }

    }
}
