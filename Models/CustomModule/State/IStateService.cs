using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hyatt.Models
{
    public interface IStateService
    {
        Task<List<StateItem>> GetAllStatesAsync();
    }
}
