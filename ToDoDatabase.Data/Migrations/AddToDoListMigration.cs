using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Data.Migrations
{
    [Migration(202508250000)]
    public class AddToDoListMigration : Migration
    {
        public override void Up()
        {
            Create.Table("lists")
                .WithColumn("id").AsGuid().PrimaryKey()
                .WithColumn("title").AsString(100).NotNullable()
                .WithColumn("is_deleted").AsBoolean().NotNullable().WithDefaultValue(false);

            Alter.Table("tasks")
                .AddColumn("list_id").AsGuid().ForeignKey("lists", "id").Nullable()
                .AddColumn("is_important").AsBoolean().NotNullable().WithDefaultValue(false)
                .AddColumn("planned_date").AsDateTime().WithDefault(SystemMethods.CurrentUTCDateTime).Nullable();
        }

        public override void Down()
        {
            Delete.Column("list_id").FromTable("tasks");
            Delete.Column("is_important").FromTable("tasks");
            Delete.Column("planned_date").FromTable("tasks");
            Delete.Table("lists");
        }
    }
}
