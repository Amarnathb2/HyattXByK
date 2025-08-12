using Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.Forms;
using System.Threading;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(SecurityQuestionsAnswersListingPage),
    slug: "create",
    uiPageType: typeof(SecurityQuestionsAnswersCreatePage),
    name: "Creating SecurityQuestionAnswer",
    templateName: TemplateNames.EDIT,
    order: 20)]
namespace Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings
{
    public class SecurityQuestionsAnswersCreatePage : CreatePage<SecurityQuestionsAnswersInfo, SecurityQuestionsAnswersEditSection>
    {
        // Bind the parent object's ID
        [PageParameter(typeof(IntPageModelBinder), typeof(CustomTableChannelSettingsEditSection))]
        public int CustomTableChannelSettingsId { get; set; }

        public SecurityQuestionsAnswersCreatePage(IFormComponentMapper formComponentMapper,
            IFormDataBinder formDataBinder,
            IPageLinkGenerator pageLinkGenerator)
            : base(formComponentMapper, formDataBinder, pageLinkGenerator)
        {
        }

        public override Task ConfigurePage()
        {
            // Add the parent object's ID to the URL
            AdditionalLinkParameters.Add(new PageParameterValues
            {
                { typeof(CustomTableChannelSettingsEditSection), CustomTableChannelSettingsId}
            });
            PageConfiguration.UIFormName = "SecurityQuestionsAnswerEdit";
            return base.ConfigurePage();
        }

        // Ensure that the child object's foreign key is set
        protected override Task FinalizeInfoObject(SecurityQuestionsAnswersInfo infoObject, IFormFieldValueProvider fieldValueProvider, CancellationToken cancellationToken)
        {
            infoObject.CustomTableChannelSettingsUId = CustomTableChannelSettingsId;

            return base.FinalizeInfoObject(infoObject, fieldValueProvider, cancellationToken);
        }
    }
}
