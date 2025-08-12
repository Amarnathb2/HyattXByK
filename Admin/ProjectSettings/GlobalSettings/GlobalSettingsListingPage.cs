using CMS.Membership;
using Hyatt.Admin.ProjectSettings;
using Hyatt.Admin.ProjectSettings.GlobalSettings;
using Hyatt.Admin.Resources;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(ProjectSettingsApplication),
    slug: "global-settings",
    uiPageType: typeof(GlobalSettingsListingPage),
    name: "Global settings",
    templateName: TemplateNames.LISTING,
    order: 0)]
namespace Hyatt.Admin.ProjectSettings.GlobalSettings
{
    public class GlobalSettingsListingPage : ListingPage
    {
        private readonly IStringLocalizer<SharedResources> stringLocalizer;
        protected override string ObjectType => GlobalSettingsKeyInfo.OBJECT_TYPE;

        public GlobalSettingsListingPage(IStringLocalizer<SharedResources> stringLocalizer) : base()
        {
            this.stringLocalizer = stringLocalizer;
        }

        public override async Task ConfigurePage()
        {
            // Determine which columns of your GlobalSettingsKeyInfo objects to show the user in the list view.
            PageConfiguration.ColumnConfigurations
                        .AddColumn(nameof(GlobalSettingsKeyInfo.GlobalSettingsKeyDisplayName), stringLocalizer["Name"])
                        .AddColumn(nameof(GlobalSettingsKeyInfo.GlobalSettingsKeyValue), stringLocalizer["Value"])
                        .AddColumn(nameof(GlobalSettingsKeyInfo.GlobalSettingsKeyNote), stringLocalizer["Note"])
                        .AddColumn(nameof(GlobalSettingsKeyInfo.GlobalSettingsKeyName), stringLocalizer["Codename"]);

            // Add a "New settings" button at the top. This will navigate the user to a "create" page.
            // We will define it in the next section.
            PageConfiguration.HeaderActions.AddLink<GlobalSettingsCreatePage>(stringLocalizer["New setting"]);

            // Add an "Edit" row action. This will navigate the user to a "edit" section for a specific instance of GlobalSettingsKeyInfo object.
            // We will define it in the next section.
            PageConfiguration.AddEditRowAction<GlobalSettingsEditSection>();

            // Define a "Delete" action for the user with sufficient permissions to remove an existing setting.
            PageConfiguration.TableActions
                .AddDeleteAction(nameof(Delete));

            await base.ConfigurePage();
        }

        // Ensure only a user with permissions to delete can perform the delete action.
        [PageCommand(Permission = SystemPermissions.DELETE)]
        public override Task<ICommandResponse<RowActionResult>> Delete(int id) => base.Delete(id);
    }
}
