using Hyatt.Admin.CountrySettings.CountryStateSettings;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.Forms;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(CountryStateSettingsEditSection),
    slug: "edit",
    uiPageType: typeof(CountryStateSettingsEditPage),
    name: "Edit country state settings key",
    templateName: TemplateNames.EDIT,
    order: 0)]
namespace Hyatt.Admin.CountrySettings.CountryStateSettings
{
    public class CountryStateSettingsEditPage : InfoEditPage<CountryStateSettingsKeyInfo>
    {
        [PageParameter(typeof(IntPageModelBinder))]
        public override int ObjectId { get; set; }

        public CountryStateSettingsEditPage(IFormComponentMapper formComponentMapper,
            IFormDataBinder formDataBinder)
            : base(formComponentMapper, formDataBinder)
        {
        }

        public override Task ConfigurePage()
        {
            PageConfiguration.UIFormName = "countrystatesettingskeyedit";
            return base.ConfigurePage();
        }
    }
}
