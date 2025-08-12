using CMS.Core;
using Hyatt.Models;
using Kentico.Content.Web.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hyatt.Components.FooterSettingViewComponent
{
    public class FooterSettingViewComponent : ViewComponent
    {
        private readonly FooterSettingRepository footerSettingRepository;
        private readonly IPreferredLanguageRetriever currentLanguageRetriever;
        private readonly IEventLogService eventLogService;

        public FooterSettingViewComponent(FooterSettingRepository footerSettingRepository, IPreferredLanguageRetriever currentLanguageRetriever, IEventLogService eventLogService)
        {
            this.footerSettingRepository = footerSettingRepository;
            this.currentLanguageRetriever = currentLanguageRetriever;
            this.eventLogService = eventLogService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var languageName = currentLanguageRetriever.Get();
                var viewModel = await footerSettingRepository.GetFooterItem(languageName);
                var footerData = viewModel.FirstOrDefault();
                if (footerData != null)
                {
                    var model = new FooterSettingViewModel
                    {
                        FooterMenu = footerData.FooterMenu,
                        FooterDescription = footerData.FooterDescription,
                        FooterLogo = footerData.FooterLogo,
                        SocialMedia = footerData.SocialMedia,
                    };

                    return View("~/Components/FooterSettingViewComponent/_FooterSetting.cshtml", model);
                }

                return View("~/Components/FooterSettingViewComponent/_FooterSetting.cshtml", new FooterSettingViewModel());
            }
            catch (Exception ex)
            {
                eventLogService.LogException("FooterSettingViewComponent", "InvokeAsync", ex, ex.Message);
                return View("~/Components/FooterSettingViewComponent/_FooterSetting.cshtml", new FooterSettingViewModel());
            }
        }

    }
}
