using Microsoft.Extensions.DependencyInjection;
using Oqtane.Services;
using GIBS.Module.NavigationHelper.Services;

namespace GIBS.Module.NavigationHelper.Startup
{
    public class ClientStartup : IClientStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddScoped<INavigationHelperService, NavigationHelperService>();
        }
    }
}
