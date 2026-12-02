using Oqtane.Models;
using Oqtane.Modules;

namespace GIBS.Module.NavigationHelper
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "NavigationHelper",
            Description = "Website Navigation Helper",
            Version = "11.0.0",
            ServerManagerType = "GIBS.Module.NavigationHelper.Manager.NavigationHelperManager, GIBS.Module.NavigationHelper.Server.Oqtane",
            ReleaseVersions = "1.0.0,1.0.1,10.0.1,10.0.2,11.0.0",
            Dependencies = "GIBS.Module.NavigationHelper.Shared.Oqtane",
            PackageName = "GIBS.Module.NavigationHelper" 
        };
    }
}
