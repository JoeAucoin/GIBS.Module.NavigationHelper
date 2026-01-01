using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIBS.Module.NavigationHelper.Repository
{
    public interface INavigationHelperRepository
    {
        IEnumerable<Models.NavigationHelper> GetNavigationHelpers(int ModuleId);
        Models.NavigationHelper GetNavigationHelper(int NavigationHelperId);
        Models.NavigationHelper GetNavigationHelper(int NavigationHelperId, bool tracking);
        Models.NavigationHelper AddNavigationHelper(Models.NavigationHelper NavigationHelper);
        Models.NavigationHelper UpdateNavigationHelper(Models.NavigationHelper NavigationHelper);
        void DeleteNavigationHelper(int NavigationHelperId);
    }
}
