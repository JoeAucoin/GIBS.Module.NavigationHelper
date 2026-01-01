using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Oqtane.Modules;
using Oqtane.Models;
using Oqtane.Infrastructure;
using Oqtane.Interfaces;
using Oqtane.Enums;
using Oqtane.Repository;
using GIBS.Module.NavigationHelper.Repository;
using System.Threading.Tasks;

namespace GIBS.Module.NavigationHelper.Manager
{
    public class NavigationHelperManager : MigratableModuleBase, IInstallable, IPortable, ISearchable
    {
        private readonly INavigationHelperRepository _NavigationHelperRepository;
        private readonly IDBContextDependencies _DBContextDependencies;

        public NavigationHelperManager(INavigationHelperRepository NavigationHelperRepository, IDBContextDependencies DBContextDependencies)
        {
            _NavigationHelperRepository = NavigationHelperRepository;
            _DBContextDependencies = DBContextDependencies;
        }

        public bool Install(Tenant tenant, string version)
        {
            return Migrate(new NavigationHelperContext(_DBContextDependencies), tenant, MigrationType.Up);
        }

        public bool Uninstall(Tenant tenant)
        {
            return Migrate(new NavigationHelperContext(_DBContextDependencies), tenant, MigrationType.Down);
        }

        public string ExportModule(Oqtane.Models.Module module)
        {
            string content = "";
            List<Models.NavigationHelper> NavigationHelpers = _NavigationHelperRepository.GetNavigationHelpers(module.ModuleId).ToList();
            if (NavigationHelpers != null)
            {
                content = JsonSerializer.Serialize(NavigationHelpers);
            }
            return content;
        }

        public void ImportModule(Oqtane.Models.Module module, string content, string version)
        {
            List<Models.NavigationHelper> NavigationHelpers = null;
            if (!string.IsNullOrEmpty(content))
            {
                NavigationHelpers = JsonSerializer.Deserialize<List<Models.NavigationHelper>>(content);
            }
            if (NavigationHelpers != null)
            {
                foreach(var NavigationHelper in NavigationHelpers)
                {
                    _NavigationHelperRepository.AddNavigationHelper(new Models.NavigationHelper { ModuleId = module.ModuleId, Name = NavigationHelper.Name });
                }
            }
        }

        public Task<List<SearchContent>> GetSearchContentsAsync(PageModule pageModule, DateTime lastIndexedOn)
        {
           var searchContentList = new List<SearchContent>();

           foreach (var NavigationHelper in _NavigationHelperRepository.GetNavigationHelpers(pageModule.ModuleId))
           {
               if (NavigationHelper.ModifiedOn >= lastIndexedOn)
               {
                   searchContentList.Add(new SearchContent
                   {
                       EntityName = "GIBSNavigationHelper",
                       EntityId = NavigationHelper.NavigationHelperId.ToString(),
                       Title = NavigationHelper.Name,
                       Body = NavigationHelper.Name,
                       ContentModifiedBy = NavigationHelper.ModifiedBy,
                       ContentModifiedOn = NavigationHelper.ModifiedOn
                   });
               }
           }

           return Task.FromResult(searchContentList);
        }
    }
}
