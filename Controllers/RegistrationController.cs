using CMS.ContentEngine;
using CMS.Helpers;
using CMS.Membership;
using CMS.Websites;
using CMS.Websites.Routing;
using Hyatt;
using Hyatt.MemberCustomization;
using Hyatt.Models;
using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
[assembly: RegisterWebPageRoute(
    contentTypeName: Registration.CONTENT_TYPE_NAME,
    controllerType: typeof(Hyatt.Controllers.RegistrationController))]

namespace Hyatt.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IContentQueryExecutor contentQueryExecutor;
        private readonly IWebPageDataContextRetriever webPageDataContextRetriever;
        private readonly IWebsiteChannelContext webSiteChannelContext;
        private readonly IPreferredLanguageRetriever preferredLanguageRetriever;
        private readonly IStateService _stateService;
        private readonly ICountryService _countryService;
        private readonly ISecurityQuestionServices _securityQuestionService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly IUserRoleInfoProvider userRoleProvider;
        private readonly IRoleInfoProvider roleInfoProvider;
        public RegistrationController(
        IContentQueryExecutor contentQueryExecutor,
        IWebPageDataContextRetriever webPageDataContextRetriever,
        IWebsiteChannelContext webSiteChannelContext,
        IPreferredLanguageRetriever preferredLanguageRetriever,
        IStateService stateService,
        ICountryService countryService,
        ISecurityQuestionServices securityQuestionService,
        IUserInfoProvider userInfoProvider,
        IUserRoleInfoProvider userRoleProvider,
        IRoleInfoProvider roleInfoProvider)
        {
            this.contentQueryExecutor = contentQueryExecutor;
            this.webPageDataContextRetriever = webPageDataContextRetriever;
            this.webSiteChannelContext = webSiteChannelContext;
            this.preferredLanguageRetriever = preferredLanguageRetriever;
            this.userRoleProvider = userRoleProvider;
            _stateService = stateService;
            _countryService = countryService;
            _securityQuestionService = securityQuestionService;
            _userInfoProvider = userInfoProvider;
            this.roleInfoProvider = roleInfoProvider;
        }
        public async Task<IActionResult> Index()
        {
            var context = webPageDataContextRetriever.Retrieve();
            var builder = new ContentItemQueryBuilder()
                                .ForContentType(
                                    Registration.CONTENT_TYPE_NAME,
                                    config => config
                                        .Where(where => where.WhereEquals(nameof(WebPageFields.WebPageItemID), context.WebPage.WebPageItemID))
                                        .WithLinkedItems(1)
                                        .ForWebsite(webSiteChannelContext.WebsiteChannelName)
                                    )
                                .InLanguage(preferredLanguageRetriever.Get());

            var queryExecutorOptions = new ContentQueryExecutionOptions
            {
                ForPreview = webSiteChannelContext.IsPreview
            };

            var pages = await contentQueryExecutor.GetMappedWebPageResult<Registration>(builder, queryExecutorOptions);

            var model = RegistrationViewModel.GetViewModel(pages.FirstOrDefault());

            // Populate Country List
            model.CountryList = await GetCountryListAsync();
            model.StatesList = await GetStateListAsync();
            model.SecurityQuestionList = await GetSecurityQuestionListAsync();

            string defaultCountry = "United States";


            return View("~/Views/Registration/Registration.cshtml", model);
        }

        [Route("/Registration/LoadStates")]
        public async Task<JsonResult> LoadStates(string country)
        {
            var stateList = await GetStateByCountryAsync(country);

            var data = new
            {
                StateList = stateList
                //Affiliation = consortiaAffiliation // Uncomment when needed
            };

            return Json(data);
        }

        public async Task<IEnumerable<SelectListItem>> GetStateByCountryAsync(string countryName)
        {
            if (string.IsNullOrWhiteSpace(countryName))
            {
                return Enumerable.Empty<SelectListItem>();
            }

            var countries = await _countryService.GetAllCountriesAsync();

            var matchedCountry = countries
                .FirstOrDefault(c => string.Equals(c.CountryTwoLetterCode, countryName, StringComparison.OrdinalIgnoreCase));

            if (matchedCountry == null)
            {
                return Enumerable.Empty<SelectListItem>();
            }

            var countryId = matchedCountry.CountryID;

            var states = await _stateService.GetAllStatesAsync();

            var filteredStates = states
                .Where(s => s.CountryID == countryId)
                .OrderBy(s => s.StateDisplayName)
                .Select(s => new SelectListItem
                {
                    Value = s.StateCode,
                    Text = s.StateDisplayName
                });

            return filteredStates;
        }

        [HttpPost("/Registration")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegistrationViewModel model)
        {
            string defaultCountry = "United States";
            string roleName = "TravelAgent";

            if (!ModelState.IsValid)
            {
                await PopulateRegistrationDropdowns(model);
                return View("~/Views/Registration/Registration.cshtml", model);
            }

            string optedIn = model.OptedIn ? "yes" : "no";
            string optedinEmails = model.OptedInEmails ? "yes" : "no";

            var user = new ExtendedApplicationUser
            {
                UserName = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                FullName = model.FirstName + model.LastName,
                Country = model.Country,
                AddressLine1 = model.AddressLine1,
                AddressLine2 = model.AddressLine2,
                City = model.City,
                State = model.State,
                Zip = model.PostalCode,
                PhoneNumber = model.PhoneNumber,
                AgencyName = model.AgencyName,
                IATANumber = Convert.ToString(model.IATANumber),
                WorldOfHyattNumber = model.WorldOfHyattNumber,
                ConsortiaAffiliation = model.ConsortiaAffiliation,
                UserQuestion1 = model.UserQuestion1,
                UserQuestion2 = model.UserQuestion2,
                UserQuestion3 = model.UserQuestion3,
                OptedIn = optedIn,
                OptedInEmails = optedinEmails,
                UserAnswer1 = EncryptionHelper.EncryptData(ValidationHelper.GetString(model.UserAnswer1, string.Empty)),
                UserAnswer2 = EncryptionHelper.EncryptData(ValidationHelper.GetString(model.UserAnswer2, string.Empty)),
                UserAnswer3 = EncryptionHelper.EncryptData(ValidationHelper.GetString(model.UserAnswer3, string.Empty)),
                Enabled = true
            };

            try
            {
                await PopulateRegistrationDropdowns(model);

                // ✅ Check username uniqueness
                var existingUserByName = _userInfoProvider
                    .Get()
                    .WhereEquals("UserName", model.UserName)
                    .FirstOrDefault();

                if (existingUserByName != null)
                {
                    ModelState.AddModelError(string.Empty, "User Name already exists.");
                    return View("~/Views/Registration/Registration.cshtml", model);
                }

                var existingUserByEmail = _userInfoProvider
                    .Get()
                    .WhereEquals("Email", model.Email)
                    .FirstOrDefault();

                if (existingUserByEmail != null)
                {
                    ModelState.AddModelError(string.Empty, "Your Email already exists. Please try with a different Email Id.");
                    return View("~/Views/Registration/Registration.cshtml", model);
                }

                if (!model.OptedInEmails || !model.OptedIn)
                {
                    ModelState.AddModelError(string.Empty, "You must accept and agree to the Client T&C Agreement.");
                    return View("~/Views/Registration/Registration.cshtml", model);
                }

                if (!IsQuestionUnique(model.UserQuestion1, model.UserQuestion2, model.UserQuestion3))
                {
                    ModelState.AddModelError(string.Empty, "Your Questions are not unique, please enter unique questions.");
                    return View("~/Views/Registration/Registration.cshtml", model);
                }

                // Create Kentico user
                var userInfo = new UserInfo
                {
                    UserName = model.Email,
                    Email = model.Email,
                    UserEnabled = true,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    //FullName = model.FirstName + model.LastName,
                    //Country = model.Country,
                    //AddressLine1 = model.AddressLine1,
                    //AddressLine2 = model.AddressLine2,
                    //City = model.City,
                    //State = model.State,
                    //Zip = model.PostalCode,
                    //PhoneNumber = model.PhoneNumber,
                    //AgencyName = model.AgencyName,
                    //IATANumber = Convert.ToString(model.IATANumber),
                    //WorldOfHyattNumber = model.WorldOfHyattNumber,
                    //ConsortiaAffiliation = model.ConsortiaAffiliation,
                    //UserQuestion1 = model.UserQuestion1,
                    //UserQuestion2 = model.UserQuestion2,
                    //UserQuestion3 = model.UserQuestion3,
                    //OptedIn = optedIn,
                    //OptedInEmails = optedinEmails,
                    //UserAnswer1 = EncryptionHelper.EncryptData(ValidationHelper.GetString(model.UserAnswer1, string.Empty)),
                    //UserAnswer2 = EncryptionHelper.EncryptData(ValidationHelper.GetString(model.UserAnswer2, string.Empty)),
                    //UserAnswer3 = EncryptionHelper.EncryptData(ValidationHelper.GetString(model.UserAnswer3, string.Empty)),
                    //Enabled = true
                };
                userInfo.SetValue("UserPassword", model.Password);

                await _userInfoProvider.SetAsync(userInfo);

                RoleInfo newRole = new()
                {
                    RoleDisplayName = roleName,
                    RoleName = roleName,
                    RoleDescription = "New role's description."
                };

                // Writes a role in the database
                roleInfoProvider.Set(newRole);
                //SendRegistrationSuccessfulEmail(model.Email, model.FirstName);

                //// ✅ Sign in
                //var signInResult = await signInManager.PasswordSignInAsync(model.UserName, model.Password, false, false);
                //if (signInResult.Succeeded)
                //{
                //    membershipActivitiesLogger.LogLogin(model.UserName);
                //    return Redirect(Url.Kentico().PageUrl(ContentItemIdentifiers.HOME));
                //}

                return View("~/Views/Registration/Registration.cshtml", model);
            }
            catch (Exception ex)
            {
                //eventLogService.LogException("RegistrationController", "Register", ex);
                ModelState.AddModelError(string.Empty, "Your registration was not successful.");
                return View("~/Views/Registration/Registration.cshtml", model);
            }
        }

        private async Task PopulateRegistrationDropdowns(RegistrationViewModel model)
        {
            model.CountryList = await GetCountryListAsync();
            model.StatesList = await GetStateListAsync();
            model.SecurityQuestionList = await GetSecurityQuestionListAsync();
        }


        public static bool IsQuestionUnique(string que1, string que2, string que3)
        {
            try
            {
                List<string> questionlist = new List<string>
                {
                    que1,
                    que2,
                    que3
                };

                bool isUnique = questionlist.Distinct().Count() == questionlist.Count();
                return isUnique;
            }
            catch (Exception ex)
            {

            }
            return true;
        }
        public async Task<List<SelectListItem>> GetCountryListAsync()
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return countries
                .Select(c => new SelectListItem
                {
                    Text = c.CountryDisplayName,
                    Value = c.CountryTwoLetterCode
                }).ToList();
        }

        public async Task<List<SelectListItem>> GetStateListAsync()
        {
            var states = await _stateService.GetAllStatesAsync();
            return states
                .Select(s => new SelectListItem
                {
                    Text = s.StateDisplayName,
                    Value = s.StateCode
                }).ToList();
        }

        public async Task<List<SelectListItem>> GetSecurityQuestionListAsync()
        {
            var securityQuestions = await _securityQuestionService.GetAllSecurityQuestionsAsync();
            return securityQuestions
                .Select(q => new SelectListItem
                {
                    Text = q.SecurityQuestion,
                    Value = q.SecurityQuestion
                }).ToList();
        }

        ////Testing for adding extra data to custom module through code
        //[HttpPost]
        //public async Task<IActionResult> AddCountry(string name, string displayName)
        //{

        //    await _countryService.AddCountryAsync(name, displayName, "TS1", "TST1");
        //    return RedirectToAction("Index");
        //}
    }
}
