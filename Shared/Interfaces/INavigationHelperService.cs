using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIBS.Module.NavigationHelper.Services
{
    public interface INavigationHelperService 
    {
        Task<List<Models.NavigationHelper>> GetNavigationHelpersAsync(int ModuleId);

        Task<Models.NavigationHelper> GetNavigationHelperAsync(int NavigationHelperId, int ModuleId);

        Task<Models.NavigationHelper> AddNavigationHelperAsync(Models.NavigationHelper NavigationHelper);

        Task<Models.NavigationHelper> UpdateNavigationHelperAsync(Models.NavigationHelper NavigationHelper);

        Task DeleteNavigationHelperAsync(int NavigationHelperId, int ModuleId);
    }
}
