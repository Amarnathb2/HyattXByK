using Hyatt.Admin.CountrySettings.StateChannelSettings;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.Forms;
using System.Threading;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(StateSettingKeyListingPage),
    slug: "StateSettingsKeyEdit",
    uiPageType: typeof(StateSettingKeyCreatePage),
    name: "Creating State",
    templateName: TemplateNames.EDIT,
    order: 20)]
namespace Hyatt.Admin.CountrySettings.StateChannelSettings
{
    public class StateSettingKeyCreatePage : CreatePage<StateSettingsKeyInfo, StateSettingKeyEditSection>
    {
        // Bind the parent object's ID
        [PageParameter(typeof(IntPageModelBinder), typeof(StateChannelSettingsEditSection))]
        public int StateChannelSettingsId { get; set; }

        public StateSettingKeyCreatePage(IFormComponentMapper formComponentMapper,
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
                { typeof(StateChannelSettingsEditSection), StateChannelSettingsId}
            });
            PageConfiguration.UIFormName = "StateSettingsKeyEdit";
            return base.ConfigurePage();
        }

        // Ensure that the child object's foreign key is set
        protected override Task FinalizeInfoObject(StateSettingsKeyInfo infoObject, IFormFieldValueProvider fieldValueProvider, CancellationToken cancellationToken)
        {
            infoObject.StateSettingStateChannelSettingId = StateChannelSettingsId;

            return base.FinalizeInfoObject(infoObject, fieldValueProvider, cancellationToken);
        }
    }
}
