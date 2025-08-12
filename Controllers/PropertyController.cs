using CMS.ContentEngine;
using CMS.Websites;
using CMS.Websites.Routing;
using Hyatt;
using Hyatt.Models;
using Hyatt.Models.PropertyPage;
using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
[assembly: RegisterWebPageRoute(
    contentTypeName: Property.CONTENT_TYPE_NAME,
    controllerType: typeof(Hyatt.Controllers.PropertyController))]
namespace Hyatt.Controllers
{
    public class PropertyController : Controller
    {
        private readonly IContentQueryExecutor contentQueryExecutor;
        private readonly IWebPageDataContextRetriever webPageDataContextRetriever;
        private readonly IWebsiteChannelContext webSiteChannelContext;
        private readonly IPreferredLanguageRetriever preferredLanguageRetriever;

        public PropertyController(
        IContentQueryExecutor contentQueryExecutor,
        IWebPageDataContextRetriever webPageDataContextRetriever,
        IWebsiteChannelContext webSiteChannelContext,
        IPreferredLanguageRetriever preferredLanguageRetriever)
        {
            this.contentQueryExecutor = contentQueryExecutor;
            this.webPageDataContextRetriever = webPageDataContextRetriever;
            this.webSiteChannelContext = webSiteChannelContext;
            this.preferredLanguageRetriever = preferredLanguageRetriever;
        }

        public async Task<IActionResult> Index()
        {
            var context = webPageDataContextRetriever.Retrieve();
            var builder = new ContentItemQueryBuilder()
                                .ForContentType(
                                    Property.CONTENT_TYPE_NAME,
                                    config => config
                                        .Where(where => where.WhereEquals(nameof(WebPageFields.WebPageItemID), context.WebPage.WebPageItemID))
                                        .WithLinkedItems(1)
                                        .ForWebsite(webSiteChannelContext.WebsiteChannelName)
                                    )
                                .InLanguage(preferredLanguageRetriever.Get());
            var _allProperty = new ContentItemQueryBuilder()
                                .ForContentType(
                                    Property.CONTENT_TYPE_NAME,
                                    config => config
                                        .WithLinkedItems(1)
                                        .ForWebsite(webSiteChannelContext.WebsiteChannelName)
                                    )
                                .InLanguage(preferredLanguageRetriever.Get());
            var queryExecutorOptions = new ContentQueryExecutionOptions
            {
                ForPreview = webSiteChannelContext.IsPreview
            };

            var pages = await contentQueryExecutor.GetMappedWebPageResult<Property>(builder, queryExecutorOptions);
            var _allPages = await contentQueryExecutor.GetMappedWebPageResult<Property>(_allProperty, queryExecutorOptions);

            var model = PropertyViewModel.GetViewModel(pages.FirstOrDefault());
            model.AllPages = _allPages.ToList();
            model.PageUrls = _allPages.Select(item => item.SystemFields.WebPageUrlPath).ToList();
            model.CurrentPageURL = pages.First().SystemFields.WebPageUrlPath;

            PropertyNavigationHelper.SetNavigationLinks(model, _allPages.ToList(), model.CurrentPageURL, model.PageUrls);


            return View("~/Views/PropertyPage/Property.cshtml", model);
        }
    }
}
