using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Security;
using Oqtane.Shared;
using GIBS.Module.NavigationHelper.Repository;

namespace GIBS.Module.NavigationHelper.Services
{
    public class ServerNavigationHelperService : INavigationHelperService
    {
        private readonly INavigationHelperRepository _NavigationHelperRepository;
        private readonly IUserPermissions _userPermissions;
        private readonly ILogManager _logger;
        private readonly IHttpContextAccessor _accessor;
        private readonly Alias _alias;

        public ServerNavigationHelperService(INavigationHelperRepository NavigationHelperRepository, IUserPermissions userPermissions, ITenantManager tenantManager, ILogManager logger, IHttpContextAccessor accessor)
        {
            _NavigationHelperRepository = NavigationHelperRepository;
            _userPermissions = userPermissions;
            _logger = logger;
            _accessor = accessor;
            _alias = tenantManager.GetAlias();
        }

        public Task<List<Models.NavigationHelper>> GetNavigationHelpersAsync(int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_NavigationHelperRepository.GetNavigationHelpers(ModuleId).ToList());
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Get Attempt {ModuleId}", ModuleId);
                return null;
            }
        }

        public Task<Models.NavigationHelper> GetNavigationHelperAsync(int NavigationHelperId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_NavigationHelperRepository.GetNavigationHelper(NavigationHelperId));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Get Attempt {NavigationHelperId} {ModuleId}", NavigationHelperId, ModuleId);
                return null;
            }
        }

        public Task<Models.NavigationHelper> AddNavigationHelperAsync(Models.NavigationHelper NavigationHelper)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, NavigationHelper.ModuleId, PermissionNames.Edit))
            {
                NavigationHelper = _NavigationHelperRepository.AddNavigationHelper(NavigationHelper);
                _logger.Log(LogLevel.Information, this, LogFunction.Create, "NavigationHelper Added {NavigationHelper}", NavigationHelper);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Add Attempt {NavigationHelper}", NavigationHelper);
                NavigationHelper = null;
            }
            return Task.FromResult(NavigationHelper);
        }

        public Task<Models.NavigationHelper> UpdateNavigationHelperAsync(Models.NavigationHelper NavigationHelper)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, NavigationHelper.ModuleId, PermissionNames.Edit))
            {
                NavigationHelper = _NavigationHelperRepository.UpdateNavigationHelper(NavigationHelper);
                _logger.Log(LogLevel.Information, this, LogFunction.Update, "NavigationHelper Updated {NavigationHelper}", NavigationHelper);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Update Attempt {NavigationHelper}", NavigationHelper);
                NavigationHelper = null;
            }
            return Task.FromResult(NavigationHelper);
        }

        public Task DeleteNavigationHelperAsync(int NavigationHelperId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.Edit))
            {
                _NavigationHelperRepository.DeleteNavigationHelper(NavigationHelperId);
                _logger.Log(LogLevel.Information, this, LogFunction.Delete, "NavigationHelper Deleted {NavigationHelperId}", NavigationHelperId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Delete Attempt {NavigationHelperId} {ModuleId}", NavigationHelperId, ModuleId);
            }
            return Task.CompletedTask;
        }
    }
}
