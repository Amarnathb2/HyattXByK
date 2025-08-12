using CMS.DataEngine;
using CMS.Websites.Routing;
using Hyatt.Admin.ProjectSettings.WebChannelSnippetType;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace Hyatt.Components.CodeSnippets
{
    public class CodeSnippetsViewComponent : ViewComponent
    {
        private readonly IInfoProvider<WebChannelSnippetInfo> webChannelSnippetInfoProvider;
        private readonly IInfoProvider<WebChannelSettingsInfo> webChannelSettingsInfoProvider;
        private readonly IWebsiteChannelContext websiteChannelContext;

        public CodeSnippetsViewComponent(IInfoProvider<WebChannelSnippetInfo> webChannelSnippetInfoProvider, IInfoProvider<WebChannelSettingsInfo> webChannelSettingsInfoProvider, IWebsiteChannelContext websiteChannelContext)
        {
            this.webChannelSnippetInfoProvider = webChannelSnippetInfoProvider;
            this.webChannelSettingsInfoProvider = webChannelSettingsInfoProvider;
            this.websiteChannelContext = websiteChannelContext;
        }

        public async Task<IViewComponentResult> InvokeAsync(CodeSnippetType codeSnippetType, bool addLabelComments = false)
        {
            // Retrieve the current channel
            int currentChannelID = websiteChannelContext.WebsiteChannelID;

            // Use the channel to get the associated web channel settings
            var settings = webChannelSettingsInfoProvider
                .Get()
                .WhereEquals(nameof(WebChannelSettingsInfo.WebChannelSettingsChannelID), currentChannelID)
                .AsSingleColumn(nameof(WebChannelSettingsInfo.WebChannelSettingsID));

            // Aquire snippets associated with the web channel settings
            var snippets = await webChannelSnippetInfoProvider
                .Get()
                .WhereIn(nameof(WebChannelSnippetInfo.WebChannelSnippetWebChannelSettingsID), settings)
                .WhereEquals(nameof(WebChannelSnippetInfo.WebChannelSnippetType), codeSnippetType.ToString())
                .GetEnumerableTypedResultAsync();

            // Return an IEnumerable collection of CodeSnippetViewModel objects
            var model = snippets.Select(snippet => new CodeSnippetViewModel
            {
                CodeSnippetHtml = new HtmlString(snippet.WebChannelSnippetCode),
                CodeSnippetType = snippet.WebChannelSnippetType,
                // If the view component is configured to add comment labels, use the display name
                CodeSnippetLabel = addLabelComments
                ? snippet.WebChannelSnippetDisplayName
                : string.Empty
            });
            return View("~/Components/CodeSnippets/CodeSnippetsViewComponent.cshtml", model);
        }
    }
}
