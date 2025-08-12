using Hyatt.Helpers;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.FormAnnotations;

namespace Hyatt.Components.Widgets.CountrySelector
{
    public class CountrySelectorProperties : IWidgetProperties
    {
        [DropDownComponent(Label = "Country", Order = 0, Tooltip = "Select your country", DataProviderType = typeof(CountryDropDownOptionsProvider))]
        public string Country { get; set; }

        [DropDownComponent(Label = "State", Order = 1)]
        // Assigns 'StateConfigurator' to the field using the configurator identifier and sets 'Country' as a dependency
        [FormComponentConfiguration("stateConfigurator", nameof(Country))]
        public string State { get; set; }
    }
}
