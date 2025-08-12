using CMS.DataEngine;
using CMS.Membership;
using Hyatt.Admin.CountrySettings.StateChannelSettings;
using Hyatt.Admin.Resources;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(StateChannelSettingsEditSection),
    slug: "statekeys",
    uiPageType: typeof(StateSettingKeyListingPage),
    name: "State settings",
    templateName: TemplateNames.LISTING,
    order: 10)]
namespace Hyatt.Admin.CountrySettings.StateChannelSettings
{
    public class StateSettingKeyListingPage : ListingPage
    {
        private readonly IStringLocalizer<SharedResources> stringLocalizer;
        protected override string ObjectType => StateSettingsKeyInfo.OBJECT_TYPE;

        [PageParameter(typeof(IntPageModelBinder))]
        public int StateChannelSettingsId { get; set; }

        public StateSettingKeyListingPage(IStringLocalizer<SharedResources> stringLocalizer) : base()
        {
            this.stringLocalizer = stringLocalizer;
        }

        public override Task ConfigurePage()
        {
            PageConfiguration.ColumnConfigurations
                .AddColumn(nameof(StateSettingsKeyInfo.StateDisplayName), stringLocalizer["State display name"])
                .AddColumn(nameof(StateSettingsKeyInfo.StateName), stringLocalizer["State name"])
                .AddColumn(nameof(StateSettingsKeyInfo.StateCode), stringLocalizer["State Code"]);

            PageConfiguration.HeaderActions.AddLink<StateSettingKeyCreatePage>(
                stringLocalizer["Add State"],
                parameters: new PageParameterValues
                    {
                    { typeof(StateChannelSettingsEditSection), StateChannelSettingsId }
                    });

            PageConfiguration.AddEditRowAction<StateSettingKeyEditSection>(
                parameters: new PageParameterValues
                    {
                    { typeof(StateChannelSettingsEditSection), StateChannelSettingsId }
                    });

            PageConfiguration.TableActions
                .AddDeleteAction(nameof(Delete));

            PageConfiguration.QueryModifiers
                .AddModifier((query, _) =>
                {
                    return query.Where(new WhereCondition().WhereEquals(nameof(StateSettingsKeyInfo.StateSettingStateChannelSettingId), StateChannelSettingsId));
                });

            return base.ConfigurePage();
        }

        [PageCommand(Permission = SystemPermissions.DELETE)]
        public override Task<ICommandResponse<RowActionResult>> Delete(int id) => base.Delete(id);
    }
}
