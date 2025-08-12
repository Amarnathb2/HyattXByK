using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Hyatt.Models
{
    public class RegistrationViewModel
    {
        #region Page type field
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        #endregion

        #region Registraion Custom Fields
        public bool registerSuccesfull = false;

        [DisplayName("First Name")]
        [Required(ErrorMessage = "Please enter your first name")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string FirstName { get; set; }

        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Please enter your last name")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string LastName { get; set; }

        [DisplayName("User Name")]
        public string UserName { get; set; }

        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "Please enter your email")]
        [DisplayName("Email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string Email { get; set; }

        [DataType(DataType.Password)]
        [DisplayName("Password")]
        [Required(ErrorMessage = "Please enter your password")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [DisplayName("Confirm your password")]
        [Required(ErrorMessage = "Please confirm your password")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        [Compare("Password", ErrorMessage = "Password do not match, please type same password.")]
        public string PasswordConfirmation { get; set; }


        [DisplayName("Address Line 1")]
        [MaxLength(500, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string AddressLine1 { get; set; }

        [DisplayName("Address Line 2")]
        public string AddressLine2 { get; set; }

        [DisplayName("Country")]
        [Required(ErrorMessage = "Please select a country.")]
        public string Country { get; set; }

        [DisplayName("City/Town")]
        [Required(ErrorMessage = "Please enter your city")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string City { get; set; }

        [DisplayName("State/Province")]
        public string State { get; set; }

        [DisplayName("Zip/Postal Code")]
        public string PostalCode { get; set; }

        [DisplayName("Phone Number (numbers only, no symbols.)")]

        public string PhoneNumber { get; set; }

        [DisplayName("Agency Name")]
        [Required(ErrorMessage = "Please enter your agency name")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string AgencyName { get; set; }

        [DisplayName("Consortia Affiliation")]
        [Required(ErrorMessage = "Please select consortia affiliation")]
        public string ConsortiaAffiliation { get; set; }

        [DisplayName("IATA Number")]
        [Required(ErrorMessage = "Please enter IATA number")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "IATA number should be 8 digits long")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "IATA number should contain only digits")]
        public string IATANumber { get; set; }


        [DisplayName("World Of Hyatt Number")]
        [Required(ErrorMessage = "Please enter world of hyatt number")]
        [MaxLength(10, ErrorMessage = "Maximum allowed length of the input text is {1}")]

        public string WorldOfHyattNumber { get; set; }

        [DisplayName("By registering for and enrolling on this website I agree that the data entered into this registration form may be provided to the producer and co-sponsor of this website, Northstar Travel Group who may use this information to send communications to you, and I accept the terms of Northstar's Privacy Policy.")]
        public bool OptedInEmails { get; set; }
        [DisplayName("By registering on this site, you agree to receive program updates and promotional emails from Hyatt Resorts in Hawai'i")]
        public bool OptedIn { get; set; }


        [DisplayName("User Question 1")]
        [Required(ErrorMessage = "Please select your question 1")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string UserQuestion1 { get; set; }

        [DisplayName("User Question 2")]
        [Required(ErrorMessage = "Please select your question 2")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string UserQuestion2 { get; set; }

        [DisplayName("User Question 3")]
        [Required(ErrorMessage = "Please select your question 3")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string UserQuestion3 { get; set; }

        [DisplayName("User Answer 1")]
        [Required(ErrorMessage = "Please enter your answer 1")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string UserAnswer1 { get; set; }

        [DisplayName("User Answer 2")]
        [Required(ErrorMessage = "Please enter your answer 2")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string UserAnswer2 { get; set; }

        [DisplayName("User Answer 3")]
        [Required(ErrorMessage = "Please enter your answer 3")]
        [MaxLength(100, ErrorMessage = "Maximum allowed length of the input text is {1}")]
        public string UserAnswer3 { get; set; }
        #endregion

        public List<SelectListItem> StatesList { get; set; } = new();
        public List<SelectListItem> CountryList { get; set; } = new();
        public List<SelectListItem> SecurityQuestionList { get; set; } = new();
        public static RegistrationViewModel GetViewModel(Hyatt.Registration registration)
        {
            return new RegistrationViewModel
            {
                Title = registration.Title ?? string.Empty,
                Description = registration.Description ?? string.Empty,
            };
        }
    }
}
