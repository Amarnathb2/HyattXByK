using Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings;
using Kentico.Xperience.Admin.Base;
[assembly: UIPage(
    parentType: typeof(SecurityQuestionsAnswersListingPage),
    slug: PageParameterConstants.PARAMETERIZED_SLUG,
    uiPageType: typeof(SecurityQuestionsAnswersEditSection),
    name: "Edit securityquestionsanswers settings",
    templateName: TemplateNames.SECTION_LAYOUT,
    order: 0)]
namespace Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings
{
    public class SecurityQuestionsAnswersEditSection : EditSectionPage<SecurityQuestionsAnswersInfo>
    {
    }
}
