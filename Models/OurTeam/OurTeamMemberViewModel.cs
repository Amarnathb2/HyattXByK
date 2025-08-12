using System.Collections.Generic;

namespace Hyatt.Models
{
    public class OurTeamMemberViewModel
    {
        public string Name { get; set; }
        public IEnumerable<CMS.MediaLibrary.AssetRelatedItem> Image { get; set; }
        public string Designation { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string TwitterUrl { get; set; }
        public string FacebookUrl { get; set; }
        public string LinkedInUrl { get; set; }
        public string BingUrl { get; set; }
    }
}
