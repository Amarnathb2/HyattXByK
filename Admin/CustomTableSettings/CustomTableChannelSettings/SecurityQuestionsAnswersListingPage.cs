using CMS.DataEngine;
using CMS.Membership;
using Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings;
using Hyatt.Admin.Resources;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(CustomTableChannelSettingsEditSection),
    slug: "securitykeys",
    uiPageType: typeof(SecurityQuestionsAnswersListingPage),
    name: "SecurityQuestionsAnswers settings",
    templateName: TemplateNames.LISTING,
    order: 10)]
namespace Hyatt.Admin.CustomTableSettings.CustomTableChannelSettings
{
    public class SecurityQuestionsAnswersListingPage : ListingPage
    {
        private readonly IStringLocalizer<SharedResources> stringLocalizer;
        protected override string ObjectType => SecurityQuestionsAnswersInfo.OBJECT_TYPE;

        [PageParameter(typeof(IntPageModelBinder))]
        public int CustomTableChannelSettingsId { get; set; }

        public SecurityQuestionsAnswersListingPage(IStringLocalizer<SharedResources> stringLocalizer) : base()
        {
            this.stringLocalizer = stringLocalizer;
        }

        public override Task ConfigurePage()
        {
            PageConfiguration.ColumnConfigurations
                .AddColumn(nameof(SecurityQuestionsAnswersInfo.SecurityQuestion), stringLocalizer["SecurityQuestion"]);


            PageConfiguration.HeaderActions.AddLink<SecurityQuestionsAnswersCreatePage>(
                stringLocalizer["Add SecurityQuestion"],
                parameters: new PageParameterValues
                    {
                    { typeof(CustomTableChannelSettingsEditSection), CustomTableChannelSettingsId }
                    });

            PageConfiguration.AddEditRowAction<SecurityQuestionsAnswersEditSection>(
                parameters: new PageParameterValues
                    {
                    { typeof(CustomTableChannelSettingsEditSection), CustomTableChannelSettingsId }
                    });

            PageConfiguration.TableActions
                .AddDeleteAction(nameof(Delete));

            PageConfiguration.QueryModifiers
                .AddModifier((query, _) =>
                {
                    return query.Where(new WhereCondition().WhereEquals(nameof(SecurityQuestionsAnswersInfo.CustomTableChannelSettingsUId), CustomTableChannelSettingsId));
                });

            return base.ConfigurePage();
        }

        [PageCommand(Permission = SystemPermissions.DELETE)]
        public override Task<ICommandResponse<RowActionResult>> Delete(int id) => base.Delete(id);
    }
}
