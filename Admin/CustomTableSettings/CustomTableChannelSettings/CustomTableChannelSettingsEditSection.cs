using Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings;
using Kentico.Xperience.Admin.Base;
[assembly: UIPage(
    parentType: typeof(CustomTableChannelSettingsListingPage),
    slug: PageParameterConstants.PARAMETERIZED_SLUG,
    uiPageType: typeof(CustomTableChannelSettingsEditSection),
    name: "Edit CustomTable",
    templateName: TemplateNames.SECTION_LAYOUT,
    order: 0)]
namespace Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings
{
    public class CustomTableChannelSettingsEditSection : EditSectionPage<CustomTableChannelSettingsInfo>
    {
    }
}
