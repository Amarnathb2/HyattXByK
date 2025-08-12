using CMS.Membership;
using Hyatt.Admin.CustomTableSettings;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.UIPages;
// Register the UI application pages - see a links and more details in the info box below.
[assembly: UIApplication(
    identifier: CustomTableSettingsApplications.IDENTIFIER,
    type: typeof(CustomTableSettingsApplications),
    slug: "customtable-settings",
    name: "CustomTable settings",
    category: BaseApplicationCategories.CONFIGURATION,
    icon: Icons.Table,
    templateName: TemplateNames.SECTION_LAYOUT)]
namespace Hyatt.Admin.CustomTableSettings
{
    [UIPermission(SystemPermissions.VIEW)]
    [UIPermission(SystemPermissions.CREATE)]
    [UIPermission(SystemPermissions.DELETE)]
    [UIPermission(SystemPermissions.UPDATE)]
    public class CustomTableSettingsApplications : ApplicationPage
    {

        public const string IDENTIFIER = "Hyatt.CustomTableSettingsApplication";
    }
}