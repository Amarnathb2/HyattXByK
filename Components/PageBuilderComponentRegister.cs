using Hyatt.Components;
using Hyatt.Components.Widgets.CountrySelector;
using Hyatt.Components.Widgets.OurResortListing;
using Hyatt.Components.Widgets.RichTextEditorWithButton;
using Hyatt.Sections;
using Kentico.PageBuilder.Web.Mvc;

[assembly: RegisterWidget(ComponentIdentifiers.RICH_TEXT_EDITOR_WITH_BUTTON,
                          "Rich Text Editor With Button Widget",
                          typeof(RichTextEditorWithButtonProperties),
                          customViewName: "~/Components/Widgets/RichTextEditorWithButton/_RichTextEditorWithButton.cshtml",
                          IconClass = "icon-l-header-text")]

[assembly: RegisterWidget(ComponentIdentifiers.COUNTRY_SELECTOR,
                          "Country Selector Widget",
                          typeof(CountrySelectorProperties),
                          customViewName: "~/Components/Widgets/CountrySelector/_CountrySelector.cshtml",
                          IconClass = "icon-l-header-text")]
[assembly: RegisterWidget(ComponentIdentifiers.OUR_RESORT_LISTING, typeof(OurResortListingViewComponent), "Our Resort Selector", typeof(OurResortListingProperties), Description = "Displays the Resort Tiles", IconClass = "icon-question-circle")]

// Sections
[assembly: RegisterSection(ComponentIdentifiers.SINGLE_COLUMN_SECTION, "1 column", typeof(ThemeSectionProperties), "~/Components/Sections/_Hyatt_SingleColumnSection.cshtml", Description = "Single-column section with one full-width zone.", IconClass = "icon-square")]
[assembly: RegisterSection(ComponentIdentifiers.TWO_COLUMN_SECTION, "2 columns - 50/50", typeof(ThemeSectionProperties), "~/Components/Sections/_Hyatt_TwoColumnSection.cshtml", Description = "Two-column section with zones layout 50% + 50%.", IconClass = "icon-l-cols-2")]
[assembly: RegisterSection(ComponentIdentifiers.THREE_COLUMN_SECTION, "3 columns - 33/33/33", typeof(ThreeColumnSectionProperties), "~/Components/Sections/ThreeColumnSection/_Hyatt_ThreeColumnSection.cshtml", Description = "Three-column section with zones layout 33% + 33% + 33%.", IconClass = "icon-l-cols-3")]
[assembly: RegisterSection(ComponentIdentifiers.SECTION_75_25, "2 columns - 75/25", typeof(ThemeSectionProperties), "~/Components/Sections/_Hyatt_Section_75_25.cshtml", Description = "Two-column section with zones layout 75% + 25%.", IconClass = "icon-l-cols-70-30")]
[assembly: RegisterSection(ComponentIdentifiers.SECTION_25_75, "2 columns - 25/75", typeof(ThemeSectionProperties), "~/Components/Sections/_Hyatt_Section_25_75.cshtml", Description = "Two-column section with zones layout 25% + 75%.", IconClass = "icon-l-cols-30-70")]
