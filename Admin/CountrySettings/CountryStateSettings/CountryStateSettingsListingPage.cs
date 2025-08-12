using CMS.Membership;
using Hyatt.Admin.CountrySettings;
using Hyatt.Admin.CountrySettings.CountryStateSettings;
using Hyatt.Admin.Resources;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;

[assembly: UIPage(
    parentType: typeof(CountrySettingsApplications),
    slug: "country-settings",
    uiPageType: typeof(CountryStateSettingsListingPage),
    name: "Country settings",
    templateName: TemplateNames.LISTING,
    order: 0)]
namespace Hyatt.Admin.CountrySettings.CountryStateSettings
{
    public class CountryStateSettingsListingPage : ListingPage
    {
        private readonly IStringLocalizer<SharedResources> stringLocalizer;
        protected override string ObjectType => CountryStateSettingsKeyInfo.OBJECT_TYPE;

        public CountryStateSettingsListingPage(IStringLocalizer<SharedResources> stringLocalizer) : base()
        {
            this.stringLocalizer = stringLocalizer;
        }

        public override async Task ConfigurePage()
        {
            // Determine which columns of your CountryStateSettingsKeyInfo objects to show the user in the list view.
            PageConfiguration.ColumnConfigurations
                        .AddColumn(nameof(CountryStateSettingsKeyInfo.CountryDisplayName), stringLocalizer["Country display name"])
                        .AddColumn(nameof(CountryStateSettingsKeyInfo.CountryName), stringLocalizer["Country name"])
                        .AddColumn(nameof(CountryStateSettingsKeyInfo.CountryTwoLetterCode), stringLocalizer["Two letter country code"])
                        .AddColumn(nameof(CountryStateSettingsKeyInfo.CountryThreeLetterCode), stringLocalizer["Three letter country code"]);

            // Add a "New settings" button at the top. This will navigate the user to a "create" page.
            // We will define it in the next section.
            PageConfiguration.HeaderActions.AddLink<CountryStateSettingsCreatePage>(stringLocalizer["New setting"]);

            // Add an "Edit" row action. This will navigate the user to a "edit" section for a specific instance of CountryStateSettingsKeyInfo object.
            // We will define it in the next section.
            PageConfiguration.AddEditRowAction<CountryStateSettingsEditSection>();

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
