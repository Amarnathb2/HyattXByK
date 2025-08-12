using CMS.ContentEngine;
using CMS.Core;
using Hyatt.Models;
using Kentico.Content.Web.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hyatt.Components.Widgets.OurResortListing
{
    public class OurResortListingViewComponent : ViewComponent
    {
        private readonly OurResortsRepository ourResortsRepository;
        private readonly IPreferredLanguageRetriever currentLanguageRetriever;
        private readonly IEventLogService eventLogService;

        public const string IDENTIFIER = "Hyatt.OurResortListingViewComponent";

        public OurResortListingViewComponent(OurResortsRepository ourResortsRepository, IPreferredLanguageRetriever currentLanguageRetriever, IEventLogService eventLogService)
        {
            this.ourResortsRepository = ourResortsRepository;
            this.currentLanguageRetriever = currentLanguageRetriever;
            this.eventLogService = eventLogService;
        }

        public async Task<ViewViewComponentResult> InvokeAsync(OurResortListingProperties properties)
        {
            try
            {
                var languageName = currentLanguageRetriever.Get();

                if (properties != null && properties.SelectedResorts.Any())
                {
                    var selectedResorts = properties.SelectedResorts.Select(i => i.Identifier).ToList();

                    var viewModel = await ourResortsRepository.GetResortDetails(selectedResorts, languageName);

                    // Sort resorts according to the order of selectedResorts
                    viewModel.Resorts = viewModel.Resorts
                        .OrderBy(p => selectedResorts.IndexOf(((IContentItemFieldsSource)p).SystemFields.ContentItemGUID));

                    return View("~/Components/Widgets/OurResortlisting/_OurResortlisting.cshtml", viewModel);
                }

                return View("~/Components/Widgets/OurResortlisting/_OurResortlisting.cshtml", new OurResortListingViewModel());
            }
            catch (Exception ex)
            {
                eventLogService.LogException("OurResortListingViewComponent", "InvokeAsync", ex, ex.Message);
                return View("~/Components/Widgets/OurResortlisting/_OurResortlisting.cshtml", new OurResortListingViewModel());
            }
        }

    }
}
