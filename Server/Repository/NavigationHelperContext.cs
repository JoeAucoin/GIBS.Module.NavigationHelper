using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Oqtane.Modules;
using Oqtane.Repository;
using Oqtane.Infrastructure;
using Oqtane.Repository.Databases.Interfaces;

namespace GIBS.Module.NavigationHelper.Repository
{
    public class NavigationHelperContext : DBContextBase, ITransientService, IMultiDatabase
    {
        public virtual DbSet<Models.NavigationHelper> NavigationHelper { get; set; }

        public NavigationHelperContext(IDBContextDependencies DBContextDependencies) : base(DBContextDependencies)
        {
            // ContextBase handles multi-tenant database connections
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Models.NavigationHelper>().ToTable(ActiveDatabase.RewriteName("GIBSNavigationHelper"));
        }
    }
}
