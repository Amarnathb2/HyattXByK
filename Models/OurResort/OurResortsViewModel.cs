using System.Linq;

namespace Hyatt.Models
{
    public class OurResortsViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string MapImage { get; set; } = string.Empty;

        public static OurResortsViewModel GetViewModel(Hyatt.OurResorts ourResorts)
        {
            var img = ourResorts?.OurResortsMapImage?.FirstOrDefault();
            return new OurResortsViewModel
            {
                Title = ourResorts.Title ?? string.Empty,
                Description = ourResorts.Description ?? string.Empty,
                MapImage = $"/getmedia/{img.Identifier}/{img.Name}" ?? string.Empty
            };
        }
    }
}
