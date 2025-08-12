using CMS.DataEngine;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hyatt.Models
{
    public class CountrySetup : IConfigureOptions<CountryViewModel>, ICountryService
    {
        private readonly IInfoProvider<CountryStateSettingsKeyInfo> countryStateSettingInfoProvider;

        public CountrySetup(IInfoProvider<CountryStateSettingsKeyInfo> countryStateSettingInfoProvider)
        {
            this.countryStateSettingInfoProvider = countryStateSettingInfoProvider;
        }

        public void Configure(CountryViewModel options)
        {
            options.Countries = GetAllCountries();
        }

        public List<CountryItem> GetAllCountries()
        {
            var allCountries = countryStateSettingInfoProvider
                .Get()
                .GetEnumerableTypedResult();

            return allCountries.Select(c => new CountryItem
            {
                CountryID = c.ContryStateSettingsKeyID,
                CountryDisplayName = c.CountryDisplayName,
                CountryName = c.CountryName,
                CountryTwoLetterCode = c.CountryTwoLetterCode,
                CountryThreeLetterCode = c.CountryThreeLetterCode
            }).ToList();
        }

        public async Task<List<CountryItem>> GetAllCountriesAsync()
        {
            return await Task.Run(() => GetAllCountries());
        }
    }

}
