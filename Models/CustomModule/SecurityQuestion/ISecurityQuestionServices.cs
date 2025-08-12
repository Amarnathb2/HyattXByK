using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hyatt.Models
{
    public interface ISecurityQuestionServices
    {
        Task<List<SecurityQuestionItem>> GetAllSecurityQuestionsAsync();
    }
}
