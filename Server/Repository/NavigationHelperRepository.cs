using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using Oqtane.Modules;

namespace GIBS.Module.NavigationHelper.Repository
{
    public class NavigationHelperRepository : INavigationHelperRepository, ITransientService
    {
        private readonly IDbContextFactory<NavigationHelperContext> _factory;

        public NavigationHelperRepository(IDbContextFactory<NavigationHelperContext> factory)
        {
            _factory = factory;
        }

        public IEnumerable<Models.NavigationHelper> GetNavigationHelpers(int ModuleId)
        {
            using var db = _factory.CreateDbContext();
            return db.NavigationHelper.Where(item => item.ModuleId == ModuleId).ToList();
        }

        public Models.NavigationHelper GetNavigationHelper(int NavigationHelperId)
        {
            return GetNavigationHelper(NavigationHelperId, true);
        }

        public Models.NavigationHelper GetNavigationHelper(int NavigationHelperId, bool tracking)
        {
            using var db = _factory.CreateDbContext();
            if (tracking)
            {
                return db.NavigationHelper.Find(NavigationHelperId);
            }
            else
            {
                return db.NavigationHelper.AsNoTracking().FirstOrDefault(item => item.NavigationHelperId == NavigationHelperId);
            }
        }

        public Models.NavigationHelper AddNavigationHelper(Models.NavigationHelper NavigationHelper)
        {
            using var db = _factory.CreateDbContext();
            db.NavigationHelper.Add(NavigationHelper);
            db.SaveChanges();
            return NavigationHelper;
        }

        public Models.NavigationHelper UpdateNavigationHelper(Models.NavigationHelper NavigationHelper)
        {
            using var db = _factory.CreateDbContext();
            db.Entry(NavigationHelper).State = EntityState.Modified;
            db.SaveChanges();
            return NavigationHelper;
        }

        public void DeleteNavigationHelper(int NavigationHelperId)
        {
            using var db = _factory.CreateDbContext();
            Models.NavigationHelper NavigationHelper = db.NavigationHelper.Find(NavigationHelperId);
            db.NavigationHelper.Remove(NavigationHelper);
            db.SaveChanges();
        }
    }
}
