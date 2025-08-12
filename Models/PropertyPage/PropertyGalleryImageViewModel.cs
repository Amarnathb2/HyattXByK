using System.Collections.Generic;

namespace Hyatt.Models
{
    public class PropertyGalleryImageViewModel
    {
        public string Title { get; set; }
        public IEnumerable<CMS.MediaLibrary.AssetRelatedItem> MainImage { get; set; }
    }
}
