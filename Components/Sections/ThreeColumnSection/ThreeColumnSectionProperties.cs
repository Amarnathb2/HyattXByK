using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Hyatt.Sections
{
    public class ThreeColumnSectionProperties : ISectionProperties
    {
        /// <summary>
        /// Title of the section.
        /// </summary>
        [TextInputComponent(Label = "Title", Order = 1)]
        public string Title { get; set; }
    }
}
