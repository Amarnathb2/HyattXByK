using Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.Forms;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(SecurityQuestionsAnswersEditSection),
    slug: "edit",
    uiPageType: typeof(SecurityQuestionAnswersEditPage),
    name: "Edit securityquestionsanswers",
    templateName: TemplateNames.EDIT,
    order: 0)]
namespace Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings
{
    public class SecurityQuestionAnswersEditPage : InfoEditPage<SecurityQuestionsAnswersInfo>
    {
        [PageParameter(typeof(IntPageModelBinder), typeof(SecurityQuestionsAnswersEditSection))]
        public override int ObjectId { get; set; }

        public SecurityQuestionAnswersEditPage(IFormComponentMapper formComponentMapper, IFormDataBinder formDataBinder)
                 : base(formComponentMapper, formDataBinder)
        {
        }

        public override Task ConfigurePage()
        {
            PageConfiguration.UIFormName = "SecurityQuestionsAnswerEdit";
            return base.ConfigurePage();
        }
    }
}
