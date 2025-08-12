using CMS.Core;
using Hyatt.Models;
using Kentico.Content.Web.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Hyatt.Components.NavigationViewComponent
{
    public class NavigationViewComponent : ViewComponent
    {
        private readonly NavigationRepository navigationRepository;
        private readonly IPreferredLanguageRetriever currentLanguageRetriever;
        private readonly IEventLogService eventLogService;

        public NavigationViewComponent(NavigationRepository navigationRepository, IPreferredLanguageRetriever currentLanguageRetriever, IEventLogService eventLogService)
        {
            this.navigationRepository = navigationRepository;
            this.currentLanguageRetriever = currentLanguageRetriever;
            this.eventLogService = eventLogService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var languageName = currentLanguageRetriever.Get();
                //var viewModel = navigationRepository.GetNavigationItemsAsync(languageName);
                var viewModel = await navigationRepository.GetMetaDataForSEOAsync(languageName);
                if (viewModel != null)
                {
                    return View("~/Components/NavigationViewComponent/_HeaderNavigation.cshtml", viewModel);
                }

                return View("~/Components/NavigationViewComponent/_HeaderNavigation.cshtml", new NavigationViewModel());
            }
            catch (Exception ex)
            {
                eventLogService.LogException("NavigationViewComponent", "InvokeAsync", ex, ex.Message);
                return View("~/Components/NavigationViewComponent/_HeaderNavigation.cshtml", new NavigationViewModel());
            }
        }

    }
}
