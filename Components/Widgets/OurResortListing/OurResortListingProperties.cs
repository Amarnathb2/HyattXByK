using CMS.ContentEngine;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;
using System.Collections.Generic;

namespace Hyatt.Components.Widgets.OurResortListing
{
    public class OurResortListingProperties : IWidgetProperties
    {
        [ContentItemSelectorComponent(Property.CONTENT_TYPE_NAME, Label = "Select Resorts", Order = 3)]
        public IEnumerable<ContentItemReference> SelectedResorts { get; set; } = new List<ContentItemReference>();
    }
}
