using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Oqtane.Shared;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using GIBS.Module.NavigationHelper.Services;
using Oqtane.Controllers;
using System.Net;
using System.Threading.Tasks;

namespace GIBS.Module.NavigationHelper.Controllers
{
    [Route(ControllerRoutes.ApiRoute)]
    public class NavigationHelperController : ModuleControllerBase
    {
        private readonly INavigationHelperService _NavigationHelperService;

        public NavigationHelperController(INavigationHelperService NavigationHelperService, ILogManager logger, IHttpContextAccessor accessor) : base(logger, accessor)
        {
            _NavigationHelperService = NavigationHelperService;
        }

        // GET: api/<controller>?moduleid=x
        [HttpGet]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<IEnumerable<Models.NavigationHelper>> Get(string moduleid)
        {
            int ModuleId;
            if (int.TryParse(moduleid, out ModuleId) && IsAuthorizedEntityId(EntityNames.Module, ModuleId))
            {
                return await _NavigationHelperService.GetNavigationHelpersAsync(ModuleId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Get Attempt {ModuleId}", moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // GET api/<controller>/5
        [HttpGet("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<Models.NavigationHelper> Get(int id, int moduleid)
        {
            Models.NavigationHelper NavigationHelper = await _NavigationHelperService.GetNavigationHelperAsync(id, moduleid);
            if (NavigationHelper != null && IsAuthorizedEntityId(EntityNames.Module, NavigationHelper.ModuleId))
            {
                return NavigationHelper;
            }
            else
            { 
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Get Attempt {NavigationHelperId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // POST api/<controller>
        [HttpPost]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Models.NavigationHelper> Post([FromBody] Models.NavigationHelper NavigationHelper)
        {
            if (ModelState.IsValid && IsAuthorizedEntityId(EntityNames.Module, NavigationHelper.ModuleId))
            {
                NavigationHelper = await _NavigationHelperService.AddNavigationHelperAsync(NavigationHelper);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Post Attempt {NavigationHelper}", NavigationHelper);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                NavigationHelper = null;
            }
            return NavigationHelper;
        }

        // PUT api/<controller>/5
        [HttpPut("{id}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Models.NavigationHelper> Put(int id, [FromBody] Models.NavigationHelper NavigationHelper)
        {
            if (ModelState.IsValid && NavigationHelper.NavigationHelperId == id && IsAuthorizedEntityId(EntityNames.Module, NavigationHelper.ModuleId))
            {
                NavigationHelper = await _NavigationHelperService.UpdateNavigationHelperAsync(NavigationHelper);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Put Attempt {NavigationHelper}", NavigationHelper);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                NavigationHelper = null;
            }
            return NavigationHelper;
        }

        // DELETE api/<controller>/5
        [HttpDelete("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task Delete(int id, int moduleid)
        {
            Models.NavigationHelper NavigationHelper = await _NavigationHelperService.GetNavigationHelperAsync(id, moduleid);
            if (NavigationHelper != null && IsAuthorizedEntityId(EntityNames.Module, NavigationHelper.ModuleId))
            {
                await _NavigationHelperService.DeleteNavigationHelperAsync(id, NavigationHelper.ModuleId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized NavigationHelper Delete Attempt {NavigationHelperId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            }
        }
    }
}
