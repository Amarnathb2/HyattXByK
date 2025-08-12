using Hyatt.Admin.ProjectSettings.WebChannelSettings;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.Forms;
using System.Threading;
using System.Threading.Tasks;
[assembly: UIPage(
    parentType: typeof(WebChannelSnippetListingPage),
    slug: "create",
    uiPageType: typeof(WebChannelSnippetCreatePage),
    name: "Create snippet",
    templateName: TemplateNames.EDIT,
    order: 20)]
namespace Hyatt.Admin.ProjectSettings.WebChannelSettings
{
    public class WebChannelSnippetCreatePage : CreatePage<WebChannelSnippetInfo, WebChannelSnippetEditSection>
    {
        // Bind the parent object's ID
        [PageParameter(typeof(IntPageModelBinder), typeof(WebChannelSettingsEditSection))]
        public int WebChannelSettingsId { get; set; }

        public WebChannelSnippetCreatePage(IFormComponentMapper formComponentMapper,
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
                { typeof(WebChannelSettingsEditSection), WebChannelSettingsId}
            });
            PageConfiguration.UIFormName = "webchannelsnippetedit";
            return base.ConfigurePage();
        }

        // Ensure that the child object's foreign key is set
        protected override Task FinalizeInfoObject(WebChannelSnippetInfo infoObject, IFormFieldValueProvider fieldValueProvider, CancellationToken cancellationToken)
        {
            infoObject.WebChannelSnippetWebChannelSettingsID = WebChannelSettingsId;

            return base.FinalizeInfoObject(infoObject, fieldValueProvider, cancellationToken);
        }
    }
}
