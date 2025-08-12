using System.Collections.Generic;
using System.Linq;

namespace Hyatt.Models
{
    public class HomePageViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string MainDescription { get; set; } = string.Empty;

        public IEnumerable<HomePageTilesViewModel> HomePageTiles { get; set; }
        public static HomePageViewModel GetViewModel(Hyatt.HomePage homePage)
        {
            var _homepage = homePage?.HomeBanner.FirstOrDefault();
            var img = _homepage?.Image?.FirstOrDefault();

            var tileViewModels = homePage?.HomeTiles?
                                .Select(tile => new HomePageTilesViewModel
                                {
                                    Title = tile.Title,
                                    Description = tile.Description,
                                    IconImageClass = tile.IconImageClass,
                                    PageLink = tile.PageLink,
                                    OpenInNewTab = tile.OpenInNewTab,
                                    IsExternalLink = tile.IsExternalLink
                                })
                                .OrderBy(t => t.Title) ?? Enumerable.Empty<HomePageTilesViewModel>().OrderBy(t => t);


            return new HomePageViewModel
            {
                Title = _homepage?.Title ?? string.Empty,
                Subtitle = _homepage?.Subtitle ?? string.Empty,
                ImageUrl = $"/getmedia/{img.Identifier}/{img.Name}" ?? string.Empty,
                MainDescription = homePage.MainDescription,
                HomePageTiles = tileViewModels.ToList()
            };
        }
    }
}
