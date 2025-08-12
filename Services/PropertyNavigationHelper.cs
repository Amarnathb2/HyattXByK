using System;
using System.Collections.Generic;
using System.Linq;

namespace Hyatt.Models.PropertyPage
{
    public static class PropertyNavigationHelper
    {
        public static void SetNavigationLinks(PropertyViewModel model, List<Property> allProperties, string currentPageUrl, List<string> urls)
        {
            if (model == null || allProperties == null || !allProperties.Any())
                return;

            var currentIndex = urls.FindIndex(u => string.Equals(u, currentPageUrl, StringComparison.OrdinalIgnoreCase));
            if (currentIndex == -1)
                return;

            var prevIndex = currentIndex - 1;
            var nextIndex = currentIndex + 1;

            if (prevIndex >= 0)
                model.PrevPageUrl = urls[prevIndex];

            if (nextIndex < urls.Count)
                model.NextPageUrl = urls[nextIndex];
        }
    }
}
