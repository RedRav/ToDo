using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Data.Migrations
{
    [Migration(202509030000)]
    public class _202509030000_AddToDoGroupMigration : Migration
    {
        public override void Down()
        {
            Delete.Table("groups");
            Delete.Column("group_id").FromTable("lists");
        }

        public override void Up()
        {
            Create.Table("groups")
                .WithColumn("id").AsGuid().PrimaryKey()
                .WithColumn("title").AsString().NotNullable()
                .WithColumn("created_at").AsDateTime().WithDefault(SystemMethods.CurrentUTCDateTime)
                .WithColumn("updated_at").AsDateTime().WithDefault(SystemMethods.CurrentUTCDateTime)
                .WithColumn("is_deleted").AsBoolean().WithDefaultValue(false);

            Alter.Table("lists")
                .AddColumn("group_id").AsGuid().ForeignKey("groups", "id").Nullable();
        }
    }
}
