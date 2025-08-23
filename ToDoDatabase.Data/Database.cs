using Dapper;
using FluentMigrator.Runner;
using Microsoft.AspNetCore.Builder;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Data
{
    public static class Database
    {
        public static void EnsureDatabase(string connectionString, string name)
        {
            var builder = new NpgsqlConnectionStringBuilder(connectionString);
            var dbName = builder.Database;
            builder.Database = "postgres";
            
            using var connection = new NpgsqlConnection(builder.ConnectionString);
            connection.Open();

            var exists = connection.QueryFirstOrDefault<bool>(
                "SELECT 1 FROM pg_database WHERE datname = @dbName",
                new { dbName = name });

            if (!exists)
            {
                connection.Execute($"CREATE DATABASE {name}");
            }
        }   

        public static IApplicationBuilder Migrate(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var runner = scope.ServiceProvider.GetService<IMigrationRunner>();
            runner.ListMigrations();
            runner.MigrateUp();
            return app;
        }
    }
}
