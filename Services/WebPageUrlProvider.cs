using CMS.Websites;
using CMS.Websites.Routing;
using Kentico.Content.Web.Mvc.Routing;
using System.Threading;
using System.Threading.Tasks;

namespace Hyatt.Services
{
    /// <inheritdoc cref="IWebPageUrlProvider"/>
    internal class WebPageUrlProvider : IWebPageUrlProvider
    {
        private readonly IWebPageUrlRetriever webPageUrlRetriever;
        private readonly IWebsiteChannelContext websiteChannelContext;
        private readonly IPreferredLanguageRetriever preferredLanguageRetriever;


        public WebPageUrlProvider(IWebPageUrlRetriever webPageUrlRetriever, IWebsiteChannelContext websiteChannelContext, IPreferredLanguageRetriever preferredLanguageRetriever)
        {
            this.webPageUrlRetriever = webPageUrlRetriever;
            this.websiteChannelContext = websiteChannelContext;
            this.preferredLanguageRetriever = preferredLanguageRetriever;
        }


        public async Task<string> HomePageUrl(string languageName = null, CancellationToken cancellationToken = default)
        {
            return await GetRelativeWebPagePath(HyattConstants.HOME_PAGE_TREE_PATH, languageName, cancellationToken);
        }


        public async Task<string> StorePageUrl(string languageName = null, CancellationToken cancellationToken = default)
        {
            return await GetRelativeWebPagePath(HyattConstants.STORE_PAGE_TREE_PATH, languageName, cancellationToken);
        }


        //public async Task<string> ShoppingCartPageUrl(string languageName = null, CancellationToken cancellationToken = default)
        //{
        //    return await GetRelativeWebPagePath(HyattConstants.SHOPPING_CART_PAGE_TREE_PATH, languageName, cancellationToken);
        //}


        //public async Task<string> CheckoutPageUrl(string languageName = null, CancellationToken cancellationToken = default)
        //{
        //    return await GetRelativeWebPagePath(HyattConstants.CHECKOUT_PAGE_TREE_PATH, languageName, cancellationToken);
        //}


        private async Task<string> GetRelativeWebPagePath(string webPageTreePath, string languageName, CancellationToken cancellationToken)
        {
            languageName ??= preferredLanguageRetriever.Get();

            return (await webPageUrlRetriever.Retrieve(webPageTreePath, websiteChannelContext.WebsiteChannelName, languageName, websiteChannelContext.IsPreview, cancellationToken)).RelativePath;
        }
    }
}
