using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;

namespace GIBS.Module.NavigationHelper.Migrations.EntityBuilders
{
    public class NavigationHelperEntityBuilder : AuditableBaseEntityBuilder<NavigationHelperEntityBuilder>
    {
        private const string _entityTableName = "GIBSNavigationHelper";
        private readonly PrimaryKey<NavigationHelperEntityBuilder> _primaryKey = new("PK_GIBSNavigationHelper", x => x.NavigationHelperId);
        private readonly ForeignKey<NavigationHelperEntityBuilder> _moduleForeignKey = new("FK_GIBSNavigationHelper_Module", x => x.ModuleId, "Module", "ModuleId", ReferentialAction.Cascade);

        public NavigationHelperEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_moduleForeignKey);
        }

        protected override NavigationHelperEntityBuilder BuildTable(ColumnsBuilder table)
        {
            NavigationHelperId = AddAutoIncrementColumn(table,"NavigationHelperId");
            ModuleId = AddIntegerColumn(table,"ModuleId");
            Name = AddMaxStringColumn(table,"Name");
            AddAuditableColumns(table);
            return this;
        }

        public OperationBuilder<AddColumnOperation> NavigationHelperId { get; set; }
        public OperationBuilder<AddColumnOperation> ModuleId { get; set; }
        public OperationBuilder<AddColumnOperation> Name { get; set; }
    }
}
