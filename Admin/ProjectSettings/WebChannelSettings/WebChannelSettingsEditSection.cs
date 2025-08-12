using Hyatt.Admin.ProjectSettings.WebChannelSettings;
using Kentico.Xperience.Admin.Base;
[assembly: UIPage(
    parentType: typeof(WebChannelSettingsListingPage),
    slug: PageParameterConstants.PARAMETERIZED_SLUG,
    uiPageType: typeof(WebChannelSettingsEditSection),
    name: "Edit",
    templateName: TemplateNames.SECTION_LAYOUT,
    order: 0)]
namespace Hyatt.Admin.ProjectSettings.WebChannelSettings
{
    public class WebChannelSettingsEditSection : EditSectionPage<WebChannelSettingsInfo>
    {
    }
}
