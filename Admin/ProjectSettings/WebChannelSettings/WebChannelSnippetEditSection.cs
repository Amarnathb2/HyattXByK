using Hyatt.Admin.ProjectSettings.WebChannelSettings;
using Kentico.Xperience.Admin.Base;
[assembly: UIPage(
    parentType: typeof(WebChannelSnippetListingPage),
    slug: PageParameterConstants.PARAMETERIZED_SLUG,
    uiPageType: typeof(WebChannelSnippetEditSection),
    name: "Edit snippets",
    templateName: TemplateNames.SECTION_LAYOUT,
    order: 0)]
namespace Hyatt.Admin.ProjectSettings.WebChannelSettings
{
    public class WebChannelSnippetEditSection : EditSectionPage<WebChannelSnippetInfo>
    {
    }
}
