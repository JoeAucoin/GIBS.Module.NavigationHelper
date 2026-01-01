using Microsoft.AspNetCore.Builder; 
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Oqtane.Infrastructure;
using GIBS.Module.NavigationHelper.Repository;
using GIBS.Module.NavigationHelper.Services;

namespace GIBS.Module.NavigationHelper.Startup
{
    public class ServerStartup : IServerStartup
    {
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // not implemented
        }

        public void ConfigureMvc(IMvcBuilder mvcBuilder)
        {
            // not implemented
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<INavigationHelperService, ServerNavigationHelperService>();
            services.AddDbContextFactory<NavigationHelperContext>(opt => { }, ServiceLifetime.Transient);
        }
    }
}
