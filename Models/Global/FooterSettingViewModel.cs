using System.Collections.Generic;

namespace Hyatt.Models
{
    public class FooterSettingViewModel
    {
        public string FooterMenu { get; set; }
        public string FooterDescription { get; set; }
        public IEnumerable<CMS.MediaLibrary.AssetRelatedItem> FooterLogo { get; set; }
        public string SocialMedia { get; set; }
    }
}
