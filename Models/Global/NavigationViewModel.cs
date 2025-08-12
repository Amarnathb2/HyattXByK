using System.Collections.Generic;

namespace Hyatt.Models
{
    public class NavigationViewModel
    {
        public string Title { get; set; }
        public string URL { get; set; }
        public string SEOTitle { get; set; }
        public string SEODescription { get; set; }
        public string SEOKeywords { get; set; }
        public bool ShowInMenu { get; set; }
        public IEnumerable<NavigationViewModel> Navigation { get; set; }
    }
}
