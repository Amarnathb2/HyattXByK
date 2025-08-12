using CMS.ContentEngine;
using CMS.Websites;
using CMS.Websites.Routing;
using Hyatt;
using Hyatt.Models;
using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
[assembly: RegisterWebPageRoute(
    contentTypeName: OurTeam.CONTENT_TYPE_NAME,
    controllerType: typeof(Hyatt.Controllers.OurTeamController))]
namespace Hyatt.Controllers
{
    public class OurTeamController : Controller
    {
        private readonly IContentQueryExecutor contentQueryExecutor;
        private readonly IWebPageDataContextRetriever webPageDataContextRetriever;
        private readonly IWebsiteChannelContext webSiteChannelContext;
        private readonly IPreferredLanguageRetriever preferredLanguageRetriever;
        public OurTeamController(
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
                                    OurTeam.CONTENT_TYPE_NAME,
                                    config => config
                                        .Where(where => where.WhereEquals(nameof(WebPageFields.WebPageItemID), context.WebPage.WebPageItemID))
                                        .WithLinkedItems(1)
                                        .ForWebsite(webSiteChannelContext.WebsiteChannelName)
                                    )
                                .InLanguage(preferredLanguageRetriever.Get());

            var queryExecutorOptions = new ContentQueryExecutionOptions
            {
                ForPreview = webSiteChannelContext.IsPreview
            };

            var pages = await contentQueryExecutor.GetMappedWebPageResult<OurTeam>(builder, queryExecutorOptions);

            var model = OurTeamViewModel.GetViewModel(pages.FirstOrDefault());
            return View("~/Views/OurTeam/OurTeam.cshtml", model);
        }
    }
}
