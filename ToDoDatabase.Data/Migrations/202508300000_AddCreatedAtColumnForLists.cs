using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Npgsql.Replication.PgOutput.Messages.RelationMessage;

namespace ToDoDatabase.Data.Migrations
{
    [Migration(202508300000)]
    public class _202508300000_AddCreatedAtColumnForLists : Migration
    {
        public override void Up()
        {
            Alter.Table("lists")
                .AddColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
                .AddColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

            Alter.Column("planned_date").OnTable("tasks")
                .AsDate().Nullable();
        }

        public override void Down()
        {
            Delete.Column("created_at").FromTable("lists");
            Delete.Column("updated_at").FromTable("lists");
            Alter.Column("planned_date").OnTable("tasks").AsDateTime().Nullable();
        }
    }
}
