using CMS.Membership;
using Kentico.Membership;

namespace Hyatt.MemberCustomization
{
    public class ExtendedApplicationUser : ApplicationUser
    {
        // Exposes the existing 'MemberId' property of the 'MemberInfo' object
        public int MemberId
        {
            get;
            set;
        }

        // Property that corresponds to a custom field specified in the Modules application in the admin UI
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string FullName { get; set; }
        public bool FeaturedAgent { get; set; }
        public string Website { get; set; }
        public string Title { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string PhoneNumber { get; set; }
        public string AgencyName { get; set; }
        public string IATANumber { get; set; }
        public string ConsortiaAffiliation { get; set; }
        public string WorldOfHyattNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string OptedIn { get; set; }
        public string OptedInEmails { get; set; }
        public string DateCertified { get; set; }
        public string UserQuestion1 { get; set; }
        public string UserAnswer1 { get; set; }
        public string UserQuestion2 { get; set; }
        public string UserAnswer2 { get; set; }
        public string UserQuestion3 { get; set; }
        public string UserAnswer3 { get; set; }

        // Ensures field mapping between Xperience member objects and the Kentico.Membership ASP.NET Identity implementation
        // Called when retrieving member from Xperience via Kentico.Membership.ApplicationUserManager<TUser>
        public override void MapFromMemberInfo(MemberInfo source)
        {
            // Calls the base class implementation of the MapFromMemberInfo method
            base.MapFromMemberInfo(source);

            // Maps the 'MemberId' property to the extended member object
            MemberId = source.MemberID;

            // Sets the value of the 'FirstName' property

            FirstName = source.GetValue<string>("FirstName", null);
            LastName = source.GetValue<string>("LastName", null);
            MiddleName = source.GetValue<string>("MiddleName", null);
            FullName = source.GetValue<string>("FullName", null);
            FeaturedAgent = source.GetValue<bool>("FeaturedAgent", false);
            Website = source.GetValue<string>("Website", null);
            Title = source.GetValue<string>("Title", null);
            Country = source.GetValue<string>("Country", null);
            City = source.GetValue<string>("City", null);
            State = source.GetValue<string>("State", null);
            Zip = source.GetValue<string>("Zip", null);
            PhoneNumber = source.GetValue<string>("PhoneNumber", null);
            AgencyName = source.GetValue<string>("AgencyName", null);
            IATANumber = source.GetValue<string>("IATANumber", null);
            ConsortiaAffiliation = source.GetValue<string>("ConsortiaAffiliation", null);
            WorldOfHyattNumber = source.GetValue<string>("WorldOfHyattNumber", null);
            AddressLine1 = source.GetValue<string>("AddressLine1", null);
            AddressLine2 = source.GetValue<string>("AddressLine2", null);
            OptedIn = source.GetValue<string>("OptedIn", null);
            OptedInEmails = source.GetValue<string>("OptedInEmails", null);
            DateCertified = source.GetValue<string>("DateCertified", null);
            UserQuestion1 = source.GetValue<string>("UserQuestion1", null);
            UserAnswer1 = source.GetValue<string>("UserAnswer1", null);
            UserQuestion2 = source.GetValue<string>("UserQuestion2", null);
            UserAnswer2 = source.GetValue<string>("UserAnswer2", null);
            UserQuestion3 = source.GetValue<string>("UserQuestion3", null);
            UserAnswer3 = source.GetValue<string>("UserAnswer3", null);
        }

        // Ensures field mapping between Xperience member objects and the Kentico.Membership ASP.NET Identity implementation
        // Called when creating or updating members using Kentico.Membership.ApplicationUserManager<TUser>
        public override void MapToMemberInfo(MemberInfo target)
        {
            // Calls the base class implementation of the MapToMemberInfo method
            base.MapToMemberInfo(target);

            // Maps the 'MemberId' property to the extended member object
            target.MemberID = MemberId;

            // Sets the value of the 'FirstName' MemberInfo field

            target.SetValue("FirstName", FirstName);
            target.SetValue("LastName", LastName);
            target.SetValue("MiddleName", MiddleName);
            target.SetValue("FullName", FullName);
            target.SetValue("FeaturedAgent", FeaturedAgent);
            target.SetValue("Website", Website);
            target.SetValue("Title", Title);
            target.SetValue("Country", Country);
            target.SetValue("City", City);
            target.SetValue("State", State);
            target.SetValue("Zip", Zip);
            target.SetValue("PhoneNumber", PhoneNumber);
            target.SetValue("AgencyName", AgencyName);
            target.SetValue("IATANumber", IATANumber);
            target.SetValue("ConsortiaAffiliation", ConsortiaAffiliation);
            target.SetValue("WorldOfHyattNumber", WorldOfHyattNumber);
            target.SetValue("AddressLine1", AddressLine1);
            target.SetValue("AddressLine2", AddressLine2);
            target.SetValue("OptedIn", OptedIn);
            target.SetValue("OptedInEmails", OptedInEmails);
            target.SetValue("DateCertified", DateCertified);
            target.SetValue("UserQuestion1", UserQuestion1);
            target.SetValue("UserAnswer1", UserAnswer1);
            target.SetValue("UserQuestion2", UserQuestion2);
            target.SetValue("UserAnswer2", UserAnswer2);
            target.SetValue("UserQuestion3", UserQuestion3);
            target.SetValue("UserAnswer3", UserAnswer3);
        }
    }
}
