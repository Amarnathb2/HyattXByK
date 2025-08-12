using CMS.DataEngine;
using CMS.Globalization;
using Hyatt.Components.Widgets.CountrySelector;
using Hyatt.Helpers;
using Kentico.Xperience.Admin.Base.Forms;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
// Registers the 'StateConfigurator' under the 'stateConfigurator' identifier
[assembly: RegisterFormComponentConfigurator("stateConfigurator", typeof(StateConfigurator))]

namespace Hyatt.Helpers
{

    public class StateConfigurator : FormComponentConfigurator<DropDownComponent>
    {
        private readonly IInfoProvider<StateInfo> stateInfoProvider;

        // Obtains required dependencies using constructor injection
        public StateConfigurator(IInfoProvider<StateInfo> stateInfoProvider)
        {
            this.stateInfoProvider = stateInfoProvider;
        }

        public override async Task Configure(DropDownComponent formComponent, IFormFieldValueProvider formFieldValueProvider, CancellationToken cancellationToken)
        {
            // Gets the identifier of the country selected in the field marked as a dependency
            var countryId = GetCountryId(formFieldValueProvider);

            // If no country is selected (typically on initial page load), hides the state selector
            if (!countryId.HasValue)
            {
                HideField(formComponent);
                return;
            }

            // Gets all states for a given country
            var states = await stateInfoProvider.Get().WhereEquals("CountryID", countryId).GetEnumerableTypedResultAsync();

            // Hides the state selector component if subdivision into states doesn't exist for the selected country
            if (!states.Any())
            {
                HideField(formComponent);
            }
            else
            {
                // Populates the state selector with states that belong to the selected country
                var stateItems = states.Select(s => s.StateID + ";" + s.StateDisplayName);
                formComponent.Properties.Options = String.Join("\r\n", stateItems);
            }
        }

        private int? GetCountryId(IFormFieldValueProvider formFieldValueProvider)
        {
            if (formFieldValueProvider.TryGet<string>(nameof(CountrySelectorProperties.Country), out var countryId))
            {
                if (!String.IsNullOrEmpty(countryId))
                {
                    return Int32.Parse(countryId);
                }
            }
            return null;
        }

        private void HideField(DropDownComponent formComponent)
        {
            formComponent.VisibilityConditions.Add(new Invisible());
        }
    }

    // Custom visibility condition that is always false, used to dynamically hide fields
    public class Invisible : VisibilityCondition
    {
        public override bool Evaluate(IFormFieldValueProvider formFieldValueProvider)
        {
            return false;
        }
    }
}
