using System.Collections.Generic;
using System.Linq;

namespace Hyatt.Models
{
    public class PropertyViewModel
    {
        public string PrevPageUrl { get; set; }
        public string NextPageUrl { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Acronym { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string BookingSubmittedEmail { get; set; } = string.Empty;
        public string FactSheetPdf { get; set; } = string.Empty;
        public string FacebookURL { get; set; } = string.Empty;
        public string PhotoResourceLink { get; set; } = string.Empty;
        public string IGUrl { get; set; } = string.Empty;
        public string PropertyImage { get; set; } = string.Empty;
        public string PhotographerName { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
        public string WebsiteLiveLink { get; set; } = string.Empty;
        public string SecondWebsite { get; set; } = string.Empty;
        public string SecondWebsiteLink { get; set; } = string.Empty;
        public string PropertyMap { get; set; } = string.Empty;
        public bool RewardsAvailable { get; set; }
        public string NodeId { get; set; } = string.Empty;
        public List<string> PageUrls { get; set; } = new List<string>();
        public string CurrentPageURL { get; set; } = string.Empty;
        public IEnumerable<Hyatt.Property> AllPages { get; set; }
        public IEnumerable<PropertyGalleryImageViewModel> GalleryImage { get; set; }
        public static PropertyViewModel GetViewModel(Hyatt.Property property)
        {
            var img = property?.Image?.FirstOrDefault();
            var prop_img = property?.PropertyMap?.FirstOrDefault();

            var _galleryImage = property.PropertyGallery
                                .Select(imgGal => new PropertyGalleryImageViewModel
                                {
                                    Title = imgGal.Title,
                                    MainImage = imgGal.MainImage
                                });


            return new PropertyViewModel
            {

                Title = property.Title ?? string.Empty,
                Acronym = property.Acronym ?? string.Empty,
                Description = property.Description ?? string.Empty,
                Address = property.Address ?? string.Empty,
                City = property.City ?? string.Empty,
                State = property.State ?? string.Empty,
                Country = property.Country ?? string.Empty,
                Zip = property.Zip ?? string.Empty,
                Phone = property.Phone ?? string.Empty,
                EmailAddress = property.EmailAddress ?? string.Empty,
                BookingSubmittedEmail = property.BookingSubmittedEmail ?? string.Empty,
                FactSheetPdf = property.FactSheetPDF ?? string.Empty,
                FacebookURL = property.FacebookUrl ?? string.Empty,
                PhotoResourceLink = property.PhotoResourcelink ?? string.Empty,
                IGUrl = property.IGUrl ?? string.Empty,
                PropertyImage = $"/getmedia/{img.Identifier}/{img.Name}" ?? string.Empty,
                PhotographerName = property.PhotographerName ?? string.Empty,
                Website = property.Website ?? string.Empty,
                WebsiteLiveLink = property.WebsiteLiveLink ?? string.Empty,
                SecondWebsite = property.SecondWebsite ?? string.Empty,
                SecondWebsiteLink = property.SecondWebsiteLink ?? string.Empty,
                PropertyMap = prop_img != null ? $"/getmedia/{prop_img.Identifier}/{prop_img.Name}" : string.Empty,
                RewardsAvailable = property.RewardsAvailable,
                GalleryImage = _galleryImage
            };
        }
    }
}
