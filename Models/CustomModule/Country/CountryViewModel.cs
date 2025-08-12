using System.Collections.Generic;

namespace Hyatt.Models
{
    public class CountryViewModel
    {
        public List<CountryItem> Countries { get; set; } = new();
    }

    public class CountryItem
    {
        public string CountryDisplayName { get; set; }
        public string CountryName { get; set; }
        public string CountryTwoLetterCode { get; set; }
        public string CountryThreeLetterCode { get; set; }
        public int CountryID { get; internal set; }
    }
}
