using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Data.Migrations
{
    [Migration(202508172000)]
    public class InitialMigration : Migration
    {
        public override void Up()
        {
            Create.Table("tasks")
                .WithColumn("id").AsGuid().PrimaryKey()
                .WithColumn("title").AsString(100).NotNullable()
                .WithColumn("description").AsString().Nullable()
                .WithColumn("is_completed").AsBoolean().NotNullable().WithDefaultValue(false)
                .WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
                .WithColumn("is_deleted").AsBoolean().NotNullable().WithDefaultValue(false);
        }

        public override void Down()
        {
            Delete.Table("tasks");
        }
    }
}
