using Hyatt.Admin.CountrySettings.StateChannelSettings;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.Forms;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(StateSettingKeyEditSection),
    slug: "StateSettingsKeyEdit",
    uiPageType: typeof(StateSettingKeyEditPage),
    name: "Edit setting",
    templateName: TemplateNames.EDIT,
    order: 0)]
namespace Hyatt.Admin.CountrySettings.StateChannelSettings
{
    public class StateSettingKeyEditPage : InfoEditPage<StateSettingsKeyInfo>
    {
        [PageParameter(typeof(IntPageModelBinder), typeof(StateSettingKeyEditSection))]
        public override int ObjectId { get; set; }

        public StateSettingKeyEditPage(IFormComponentMapper formComponentMapper, IFormDataBinder formDataBinder)
                 : base(formComponentMapper, formDataBinder)
        {
        }

        public override Task ConfigurePage()
        {
            PageConfiguration.UIFormName = "StateSettingsKeyEdit";
            return base.ConfigurePage();
        }
    }
}
