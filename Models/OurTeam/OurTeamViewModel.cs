using System.Collections.Generic;
using System.Linq;

namespace Hyatt.Models
{
    public class OurTeamViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IEnumerable<OurTeamMemberViewModel> TeamMembers { get; set; }

        public static OurTeamViewModel GetViewModel(Hyatt.OurTeam ourTeam)
        {
            var img = ourTeam.TeamMembers.FirstOrDefault()?.Image;
            var ourTeamMembers = ourTeam.TeamMembers?.Select(teamMember => new OurTeamMemberViewModel
            {
                Name = teamMember.Name,
                Image = teamMember.Image,
                Designation = teamMember.Designation,
                Address = teamMember.Address,
                ContactNumber = teamMember.ContactNumber,
                Email = teamMember.Email,
                TwitterUrl = teamMember.TwitterUrl,
                FacebookUrl = teamMember.FacebookUrl,
                LinkedInUrl = teamMember.LinkedinUrl,
                BingUrl = teamMember.BingUrl,
            });

            return new OurTeamViewModel
            {
                Title = ourTeam.Title ?? string.Empty,
                Description = ourTeam.Description ?? string.Empty,
                TeamMembers = ourTeamMembers.ToList(),
            };
        }
    }
}
