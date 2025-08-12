using System.Collections.Generic;

namespace Hyatt.Components.Widgets.OurResortListing
{
    public class OurResortListingViewModel
    {
        public List<string> PropertyUrls { get; set; } = new List<string>();
        public IEnumerable<Property> Resorts { get; set; }
    }
}
