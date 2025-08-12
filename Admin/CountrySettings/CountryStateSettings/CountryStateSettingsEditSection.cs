using Hyatt.Admin.CountrySettings.CountryStateSettings;
using Kentico.Xperience.Admin.Base;
[assembly: UIPage(
    parentType: typeof(CountryStateSettingsListingPage),
    slug: PageParameterConstants.PARAMETERIZED_SLUG,
    uiPageType: typeof(CountryStateSettingsEditSection),
    name: "Edit",
    templateName: TemplateNames.SECTION_LAYOUT,
    order: 10)]
namespace Hyatt.Admin.CountrySettings.CountryStateSettings
{
    public class CountryStateSettingsEditSection : EditSectionPage<CountryStateSettingsKeyInfo>
    {
    }
}
