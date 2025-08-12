using CMS.DataEngine;
using System;
using System.Threading.Tasks;

namespace Hyatt.Repository
{
    public class CountryService
    {
        private readonly IInfoProvider<CountryStateSettingsKeyInfo> _countryProvider;

        public CountryService(IInfoProvider<CountryStateSettingsKeyInfo> countryProvider)
        {
            _countryProvider = countryProvider;
        }

        public async Task AddCountryAsync(string name, string displayName, string twoLetterCode, string threeLetterCode)
        {
            var country = new CountryStateSettingsKeyInfo
            {
                CountryName = name,
                CountryDisplayName = displayName,
                CountryTwoLetterCode = twoLetterCode,
                CountryThreeLetterCode = threeLetterCode,
                CountryGUID = Guid.NewGuid(),
                CountryLastModified = DateTime.UtcNow.ToString("o") // or DateTime.UtcNow.ToString()
            };

            await _countryProvider.SetAsync(country);
        }
    }
}
