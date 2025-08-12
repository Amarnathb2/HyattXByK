using CMS.DataEngine;
using Kentico.Xperience.Admin.Base.FormAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hyatt.Helpers
{
    public class CountryDropDownOptionsProvider : IDropDownOptionsProvider
    {
        private readonly IInfoProvider<Hyatt.CountryInfo> countryProvider;

        // Obtains required dependencies using constructor injection
        public CountryDropDownOptionsProvider(IInfoProvider<Hyatt.CountryInfo> countryProvider)
        {
            this.countryProvider = countryProvider;
        }

        public async Task<IEnumerable<DropDownOptionItem>> GetOptionItems()
        {
            // Retrieves all countries from the database
            // Transforms country data to the drop-down item format
            return (await countryProvider.Get().GetEnumerableTypedResultAsync())
                                               .Select(c => new DropDownOptionItem()
                                               {
                                                   Value = c.CountryID.ToString(),
                                                   Text = c.CountryDisplayName
                                               });
        }
    }
}
