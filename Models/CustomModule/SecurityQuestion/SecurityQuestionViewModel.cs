using System.Collections.Generic;

namespace Hyatt.Models
{
    public class SecurityQuestionViewModel
    {
        public List<SecurityQuestionItem> SecurityQuestions { get; set; }
    }
    public class SecurityQuestionItem
    {
        public string SecurityQuestion { get; set; }
    }

}
