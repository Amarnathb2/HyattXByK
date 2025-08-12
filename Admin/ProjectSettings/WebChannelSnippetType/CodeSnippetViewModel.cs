using Microsoft.AspNetCore.Html;

namespace Hyatt.Admin.ProjectSettings.WebChannelSnippetType
{
    public class CodeSnippetViewModel
    {
        public HtmlString CodeSnippetHtml { get; set; } = new HtmlString(string.Empty);
        public string CodeSnippetType { get; set; } = string.Empty;
        public string CodeSnippetLabel { get; set; } = string.Empty;
    }
}
