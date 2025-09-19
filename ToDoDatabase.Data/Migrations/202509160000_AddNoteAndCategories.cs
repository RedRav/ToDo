using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Data.Migrations
{
    [Migration(202509160000)]
    public class _202509160000_AddNoteAndCategories : Migration
    {
        public override void Down()
        {
            Delete.Column("note").FromTable("tasks");
            Delete.Column("categories").FromTable("tasks");
        }

        public override void Up()
        {
            Alter.Table("tasks")
                .AddColumn("note").AsString().Nullable()
                .AddColumn("categories").AsString().Nullable();
        }
    }
}
