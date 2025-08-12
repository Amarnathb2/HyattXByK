using System.Collections.Generic;

namespace Hyatt.Models
{
    public class StateViewModel
    {
        public List<StateItem> States { get; set; } = new();
    }
    public class StateItem
    {
        public string StateDisplayName { get; set; }
        public string StateName { get; set; }
        public string StateCode { get; set; }
        public int CountryID { get; set; }
    }
}
