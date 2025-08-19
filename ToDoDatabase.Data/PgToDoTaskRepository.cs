using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Dapper;
using System.Linq.Expressions;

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
            const string sql = @"INSERT INTO tasks (id, title, description, is_completed, created_at, is_deleted)
                                VALUES (@Id, @Title, @Description, @IsCompleted, @CreatedAt, @IsDeleted)
                                RETURNING *";

            return await connection.QuerySingleAsync<ToDoTask>(sql, entity);
        }

        public async Task<bool> Delete(ToDoTask entity)
        {
            const string sql = @"UPDATE tasks
                                SET is_deleted = @IsDeleted
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            int affectedRows = await connection.ExecuteAsync(sql, new { Id = entity.Id, IsDeleted = true });
            return affectedRows > 0;
        }

        public async Task<IEnumerable<ToDoTask>> GetAll()
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoTask>("SELECT * FROM tasks WHERE is_deleted = false");
        }

        public async Task<ToDoTask?> GetById(Guid id)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ToDoTask>(
                "SELECT * FROM tasks WHERE id = @Id AND is_deleted = false",
                new { Id = id });
        }

        public async Task<ToDoTask?> Update(Guid id, ToDoTask entity)
        {
            const string sql = @"UPDATE tasks
                                SET title = @Title,
                                    description = @Description
                                WHERE id = @Id
                                RETURNING *";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ToDoTask>(sql, new 
            { 
                Id = id,
                Title = entity.Title,
                Description = entity.Description
            });
        }

        public async Task<bool> UpdateCompletionStatus(Guid id, bool isCompleted)
        {
            const string sql = @"UPDATE tasks
                                SET is_completed = @IsCompleted
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            int affectedRows = await connection.ExecuteAsync(sql, new { Id = id, IsCompleted = isCompleted});
            return affectedRows > 0;
        }
    }
}
