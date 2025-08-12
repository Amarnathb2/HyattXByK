using Hyatt;
using Hyatt.Models;
using Kentico.PageBuilder.Web.Mvc.PageTemplates;

[assembly: RegisterPageTemplate(
    identifier: PointsForParadisePageTemplate.IDENTIFIER,
    name: "PointsForParadise page content type template",
    customViewName: "~/Views/PointsForParadise/PointsForParadise.cshtml",
    ContentTypeNames = [PointsForParadise.CONTENT_TYPE_NAME],
    IconClass = "xp-market")]
namespace Hyatt.Models
{
    public class PointsForParadisePageTemplate
    {
        public const string IDENTIFIER = "Hyatt.PointForParadisePagePageTemplate";
    }
}
