using CMS.ContentEngine;
using CMS.Helpers;
using CMS.Websites;
using CMS.Websites.Routing;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hyatt.Models
{
    public class NavigationRepository : ContentRepositoryBase
    {
        private readonly IContentQueryExecutor executor;
        private readonly IWebsiteChannelContext websiteChannelContext;
        private readonly IContentQueryResultMapper contentQueryResultMapper;

        public NavigationRepository(IWebsiteChannelContext websiteChannelContext, IContentQueryExecutor executor, IContentQueryResultMapper contentQueryResultMapper, IProgressiveCache cache)
            : base(websiteChannelContext, executor, cache)
        {
            this.websiteChannelContext = websiteChannelContext;
            this.executor = executor;
            this.contentQueryResultMapper = contentQueryResultMapper;
        }

        public async Task<IEnumerable<NavigationViewModel>> GetMetaDataForSEOAsync(string languageName)
        {
            int maxLevel = 2;

            // Step 1: Get main content with SEO data
            var builder = new ContentItemQueryBuilder()
                .ForContentTypes(ct =>
                {
                    ct.OfReusableSchema("GlobalMenuSetting")
                      .WithContentTypeFields()
                      .WithLinkedItems(maxLevel);
                })
                .InLanguage(languageName);

            var result = await executor.GetResult(builder, ModelBinder);

            // Step 2: Get URL/TreePath data
            var languagePaths = await GetLanguagePathsAsync(languageName);
            List<NavigationViewModel> finalResult = new List<NavigationViewModel>();

            foreach (var main_item in result)
            {
                int seoTitleNormalized = main_item.SystemFields.ContentItemID;

                var match = languagePaths.FirstOrDefault(path =>
                {
                    var pathNormalized = path.ContentItemId;
                    return seoTitleNormalized.Equals(pathNormalized);
                });

                finalResult.Add(new NavigationViewModel
                {
                    Title = match.UrlPath,
                    URL = match.UrlPath,
                    ShowInMenu = main_item.ShowInMenu,
                    SEOTitle = main_item.SEOTitle,
                    SEODescription = main_item.SEODescription,
                    SEOKeywords = main_item.SEOKeywords

                });
            }


            return finalResult;
        }

        private async Task<IEnumerable<(string UrlPath, string TreePath, int ContentItemId)>> GetLanguagePathsAsync(string languageName)
        {
            var options = new ContentQueryExecutionOptions
            {
                ForPreview = false,
                IncludeSecuredItems = false
            };

            var databuilder = new ContentItemQueryBuilder()
                .ForContentTypes(ct => ct.OfReusableSchema("GlobalMenuSetting").ForWebsite())
                .InLanguage(languageName)
                .Parameters(p => p.Columns(
                    nameof(IWebPageContentQueryDataContainer.WebPageUrlPath),
                    nameof(IWebPageContentQueryDataContainer.WebPageItemTreePath),
                    nameof(IWebPageContentQueryDataContainer.WebPageItemContentItemID)
                    ));
            return await executor.GetWebPageResult(
                databuilder,
                data => (
                    UrlPath: data.WebPageUrlPath,
                    TreePath: data.WebPageItemTreePath,
                    ContentItemId: data.WebPageItemContentItemID
                ),
                options);
        }

        private Dto ModelBinder(IContentQueryDataContainer container)
        {
            return contentQueryResultMapper.Map<Dto>(container);
        }

        public class Dto
        {
            public ContentItemFields SystemFields { get; set; }
            public string Title { get; set; }
            public string URL { get; set; }
            public bool ShowInMenu { get; set; }
            public string SEOTitle { get; set; }
            public string SEODescription { get; set; }
            public string SEOKeywords { get; set; }
        }

        public class SEOMetadataDto
        {


            public string Title { get; set; }
            public string URL { get; set; }
            public bool ShowInMenu { get; set; }
            public string SEOTitle { get; set; }
            public string SEODescription { get; set; }
            public string SEOKeywords { get; set; }
            public string WebPageUrlPath { get; set; }
            public string WebPageItemTreePath { get; set; }
        }
    }
}
