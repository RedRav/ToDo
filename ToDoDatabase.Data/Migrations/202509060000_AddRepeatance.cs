using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Data.Migrations
{
    [Migration(202509060000)]
    public class _202509060000_AddRepeatance : Migration
    {
        public override void Down()
        {
            Delete.Column("is_repeating").FromTable("tasks");
            Delete.Column("repeat_interval").FromTable("tasks");
            Delete.Column("repeat_type").FromTable("tasks");
            Delete.Column("repeat_days").FromTable("tasks");
        }

        public override void Up()
        {
            Alter.Table("tasks")
                .AddColumn("is_repeating").AsBoolean().WithDefaultValue(false).NotNullable()
                .AddColumn("repeat_interval").AsInt32().Nullable()
                .AddColumn("repeat_type").AsInt32().Nullable()
                .AddColumn("repeat_days").AsString().Nullable();
        }
    }
}
