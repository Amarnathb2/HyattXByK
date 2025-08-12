using Hyatt.Admin.CountrySettings.CountryStateSettings;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.Forms;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(CountryStateSettingsListingPage),
    slug: "create",
    uiPageType: typeof(CountryStateSettingsCreatePage),
    name: "Create country state settings key",
    templateName: TemplateNames.EDIT,
    order: 20)]
namespace Hyatt.Admin.CountrySettings.CountryStateSettings
{
    public class CountryStateSettingsCreatePage : CreatePage<CountryStateSettingsKeyInfo, CountryStateSettingsEditPage>
    {
        public CountryStateSettingsCreatePage(IFormComponentMapper formComponentMapper,
            IFormDataBinder formDataBinder,
            IPageLinkGenerator pageLinkGenerator)
            : base(formComponentMapper, formDataBinder, pageLinkGenerator)
        {
        }

        public override Task ConfigurePage()
        {
            PageConfiguration.UIFormName = "countrystatesettingskeyedit";
            return base.ConfigurePage();
        }
    }
}