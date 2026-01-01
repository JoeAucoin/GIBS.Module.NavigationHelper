using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Oqtane.Services;
using Oqtane.Shared;

namespace GIBS.Module.NavigationHelper.Services
{
    public class NavigationHelperService : ServiceBase, INavigationHelperService
    {
        public NavigationHelperService(HttpClient http, SiteState siteState) : base(http, siteState) { }

        private string Apiurl => CreateApiUrl("NavigationHelper");

        public async Task<List<Models.NavigationHelper>> GetNavigationHelpersAsync(int ModuleId)
        {
            List<Models.NavigationHelper> NavigationHelpers = await GetJsonAsync<List<Models.NavigationHelper>>(CreateAuthorizationPolicyUrl($"{Apiurl}?moduleid={ModuleId}", EntityNames.Module, ModuleId), Enumerable.Empty<Models.NavigationHelper>().ToList());
            return NavigationHelpers.OrderBy(item => item.Name).ToList();
        }

        public async Task<Models.NavigationHelper> GetNavigationHelperAsync(int NavigationHelperId, int ModuleId)
        {
            return await GetJsonAsync<Models.NavigationHelper>(CreateAuthorizationPolicyUrl($"{Apiurl}/{NavigationHelperId}/{ModuleId}", EntityNames.Module, ModuleId));
        }

        public async Task<Models.NavigationHelper> AddNavigationHelperAsync(Models.NavigationHelper NavigationHelper)
        {
            return await PostJsonAsync<Models.NavigationHelper>(CreateAuthorizationPolicyUrl($"{Apiurl}", EntityNames.Module, NavigationHelper.ModuleId), NavigationHelper);
        }

        public async Task<Models.NavigationHelper> UpdateNavigationHelperAsync(Models.NavigationHelper NavigationHelper)
        {
            return await PutJsonAsync<Models.NavigationHelper>(CreateAuthorizationPolicyUrl($"{Apiurl}/{NavigationHelper.NavigationHelperId}", EntityNames.Module, NavigationHelper.ModuleId), NavigationHelper);
        }

        public async Task DeleteNavigationHelperAsync(int NavigationHelperId, int ModuleId)
        {
            await DeleteAsync(CreateAuthorizationPolicyUrl($"{Apiurl}/{NavigationHelperId}/{ModuleId}", EntityNames.Module, ModuleId));
        }
    }
}
