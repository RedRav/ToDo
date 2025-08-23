using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Data.Migrations
{
    [Migration(202508212000)]
    public class AddUpdatedAtColumnMigration : Migration
    {
        public override void Up()
        {
            Alter.Table("tasks")
                .AddColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);
        }

        public override void Down()
        {
            Delete.Column("updated_at").FromTable("tasks");
        }
    }
}
