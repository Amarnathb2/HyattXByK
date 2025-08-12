using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.UIPages;
using System.Threading.Tasks;

namespace Hyatt.MemberCustomization
{
    public class MemberListExtender : PageExtender<MemberList>
    {
        public override Task ConfigurePage()
        {
            base.ConfigurePage();

            // Displays a 'FirstName' column in the listing
            Page.PageConfiguration.ColumnConfigurations.AddColumn("MiddleName");
            Page.PageConfiguration.ColumnConfigurations.AddColumn("FullName");

            return Task.CompletedTask;
        }
    }
}
