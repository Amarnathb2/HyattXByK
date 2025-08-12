using Hyatt.Admin.CountrySettings.StateChannelSettings;
using Kentico.Xperience.Admin.Base;
[assembly: UIPage(
    parentType: typeof(StateChannelSettingsListingPage),
    slug: PageParameterConstants.PARAMETERIZED_SLUG,
    uiPageType: typeof(StateChannelSettingsEditSection),
    name: "Edit State",
    templateName: TemplateNames.SECTION_LAYOUT,
    order: 0)]
namespace Hyatt.Admin.CountrySettings.StateChannelSettings
{
    public class StateChannelSettingsEditSection : EditSectionPage<StateChannelSettingInfo>
    {
    }
}
