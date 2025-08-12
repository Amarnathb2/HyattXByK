using Hyatt.Admin.ProjectSettings.GlobalSettings;
using Kentico.Xperience.Admin.Base;
[assembly: UIPage(
    parentType: typeof(GlobalSettingsListingPage),
    slug: PageParameterConstants.PARAMETERIZED_SLUG,
    uiPageType: typeof(GlobalSettingsEditSection),
    name: "Edit",
    templateName: TemplateNames.SECTION_LAYOUT,
    order: 10)]
namespace Hyatt.Admin.ProjectSettings.GlobalSettings
{
    public class GlobalSettingsEditSection : EditSectionPage<GlobalSettingsKeyInfo>
    {
    }
}
