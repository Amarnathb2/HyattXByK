using CMS.ContentEngine;
using CMS.Helpers;
using CMS.Websites;
using CMS.Websites.Routing;
using Hyatt.Components.Widgets.OurResortListing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Hyatt.Models
{
    public class OurResortsRepository : ContentRepositoryBase
    {
        private readonly IContentQueryExecutor executor;
        private readonly IWebsiteChannelContext websiteChannelContext;
        public OurResortsRepository(IWebsiteChannelContext websiteChannelContext, IContentQueryExecutor executor, IProgressiveCache cache)
            : base(websiteChannelContext, executor, cache)
        {
            this.websiteChannelContext = websiteChannelContext;
            this.executor = executor;
        }

        public async Task<IEnumerable<Property>> GetResortDetailsAsync(ICollection<Guid> resorts, string languageName, CancellationToken cancellationToken = default)
        {
            if (resorts != null && resorts.Any())
            {
                var queryBuilder = GetQueryBuilder(resorts, languageName);

                IEnumerable<Property> resortData = await executor.GetMappedWebPageResult<Property>(queryBuilder, cancellationToken: cancellationToken);
                return resortData;
            }

            return Enumerable.Empty<Property>();
        }
        public async Task<OurResortListingViewModel> GetResortDetails(ICollection<Guid> resorts, string languageName, CancellationToken cancellationToken = default)
        {
            if (resorts != null && resorts.Any())
            {
                var queryBuilder = GetQueryBuilder(resorts, languageName);
                var resortData = await executor.GetMappedWebPageResult<Property>(queryBuilder, cancellationToken: cancellationToken);
                var propertyUrls = resortData.Select(item => item.SystemFields.WebPageUrlPath).ToList();

                return new OurResortListingViewModel
                {
                    Resorts = resortData,
                    PropertyUrls = propertyUrls
                };
            }

            return new OurResortListingViewModel();
        }

        private ContentItemQueryBuilder GetQueryBuilder(IEnumerable<Guid> resorts, string languageName)
        {
            if (resorts != null)
            {
                return new ContentItemQueryBuilder()
                            .ForContentType(Property.CONTENT_TYPE_NAME,
                                config => config
                                .ForWebsite(websiteChannelContext.WebsiteChannelName, includeUrlPath: true)
                                        .WithLinkedItems(1)
                                        .Where(where => where.WhereIn(nameof(IContentQueryDataContainer.ContentItemGUID), resorts)))
                            .InLanguage(languageName);
            }

            return null;
        }

    }
}
