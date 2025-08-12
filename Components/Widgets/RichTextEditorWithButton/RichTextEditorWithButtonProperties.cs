using Kentico.Components.Web.Mvc.FormComponents;
using Kentico.Forms.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;
using System;

namespace Hyatt.Components.Widgets.RichTextEditorWithButton
{
    public class RichTextEditorWithButtonProperties : IWidgetProperties
    {
        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 0, Label = "Heading")]
        public string Heading { get; set; }

        [EditingComponent(RichTextComponent.IDENTIFIER, Order = 1, Label = "Text")]
        public string Text { get; set; }

        [EditingComponent(UrlSelector.IDENTIFIER, Label = "PDF", Order = 2)]

        public string LinkUrl { get; set; } = String.Empty;

        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 3, Label = "Link title")]
        [Kentico.Forms.Web.Mvc.VisibilityCondition(nameof(LinkUrl), ComparisonTypeEnum.IsNotEmpty)]
        public string LinkTitle { get; set; } = String.Empty;
    }
}
