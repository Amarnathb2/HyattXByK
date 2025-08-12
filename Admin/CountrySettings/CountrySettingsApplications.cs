using CMS.Membership;
using Hyatt.Admin.CountrySettings;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.UIPages;
// Register the UI application pages - see a links and more details in the info box below.
[assembly: UIApplication(
    identifier: CountrySettingsApplications.IDENTIFIER,
    type: typeof(CountrySettingsApplications),
    slug: "country-settings",
    name: "Country settings",
    category: BaseApplicationCategories.CONFIGURATION,
    icon: Icons.MapMarker,
    templateName: TemplateNames.SECTION_LAYOUT)]
namespace Hyatt.Admin.CountrySettings
{
    [UIPermission(SystemPermissions.VIEW)]
    [UIPermission(SystemPermissions.CREATE)]
    [UIPermission(SystemPermissions.DELETE)]
    [UIPermission(SystemPermissions.UPDATE)]
    public class CountrySettingsApplications : ApplicationPage
    {

        public const string IDENTIFIER = "Hyatt.CountrySettingsApplication";
    }
}