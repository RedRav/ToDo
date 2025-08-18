using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Dapper;

namespace ToDoDatabase.Data
{
    public class PgToDoTaskRepository : IToDoTaskRepository
    {
        private readonly string _connectionString;

        public PgToDoTaskRepository(Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PostgreSQL")
                ?? throw new ArgumentNullException("PostgreSQL connection string is not configured"); ;
        }

        public async Task<ToDoTask?> Create(ToDoTask entity)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            var sql = @"INSERT INTO tasks (id, title, description, is_completed, created_at, is_deleted)
                        VALUES (@Id, @Title, @Description, @IsCompleted, @CreatedAt, @IsDeleted)
                        RETURNING *";

            return await connection.QuerySingleAsync<ToDoTask>(sql, entity);
        }

        public Task Delete(ToDoTask entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ToDoTask>> GetAll()
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoTask>("SELECT * FROM tasks");
        }

        public Task<ToDoTask?> GetById(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<ToDoTask?> Update(Guid id, ToDoTask entity)
        {
            throw new NotImplementedException();
        }

        public Task UpdateCompletionStatus(Guid id, bool IsCompleted)
        {
            throw new NotImplementedException();
        }
    }
}
