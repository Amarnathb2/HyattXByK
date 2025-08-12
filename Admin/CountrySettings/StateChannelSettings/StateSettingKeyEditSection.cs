using Hyatt.Admin.CountrySettings.StateChannelSettings;
using Kentico.Xperience.Admin.Base;
[assembly: UIPage(
    parentType: typeof(StateSettingKeyListingPage),
    slug: PageParameterConstants.PARAMETERIZED_SLUG,
    uiPageType: typeof(StateSettingKeyEditSection),
    name: "Edit state settings",
    templateName: TemplateNames.SECTION_LAYOUT,
    order: 0)]
namespace Hyatt.Admin.CountrySettings.StateChannelSettings
{
    public class StateSettingKeyEditSection : EditSectionPage<StateSettingsKeyInfo>
    {
    }
}
