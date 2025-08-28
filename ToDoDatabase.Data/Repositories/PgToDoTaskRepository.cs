using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Interfaces;
using ToDoDatabase.Data.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ToDoDatabase.Data.Repositories
{
    public class PgToDoTaskRepository : IToDoTaskRepository
    {
        private readonly string _connectionString;

        public PgToDoTaskRepository(string connectionString)
        {
            _connectionString = connectionString 
                ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<ToDoTask?> Create(ToDoTask entity)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            const string sql = @"INSERT INTO tasks (id, title, description, is_completed, created_at, updated_at, is_deleted, is_important, planned_date, list_id)
                                VALUES (@Id, @Title, @Description, @IsCompleted, @CreatedAt, @UpdatedAt, @IsDeleted, @IsImportant, @PlannedDate, @ListId)
                                RETURNING *";

            return await connection.QuerySingleAsync<ToDoTask>(sql, entity);
        }

        public async Task<bool> Delete(ToDoTask entity)
        {
            const string sql = @"UPDATE tasks
                                SET is_deleted = @IsDeleted
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            int affectedRows = await connection.ExecuteAsync(sql, new { entity.Id, IsDeleted = true });
            return affectedRows > 0;
        }

        public async Task<IEnumerable<ToDoTask>> GetAll(GetAll getAll)
        {
            const string sql = @"
                SELECT id, title, description, is_completed, is_deleted, created_at, updated_at, is_important, planned_date, list_id
                FROM tasks
                WHERE is_deleted = false
                AND list_id = @ListId";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoTask>(sql, new { getAll.ListId });
        }
        
        public async Task<ToDoTask?> GetById(Guid id)
        {
            const string sql = @"
                SELECT id, title, description, is_completed, is_deleted, created_at, updated_at, is_important, planned_date, list_id
                FROM tasks
                WHERE id = @Id 
                AND is_deleted = false";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ToDoTask>(sql, new { Id = id });
        }

        public async Task<ToDoTask?> Update(Guid id, ToDoTask entity)
        {
            const string sql = @"UPDATE tasks
                                SET title = @Title,
                                    description = @Description,
                                    updated_at = @UpdatedAt
                                WHERE id = @Id
                                RETURNING *";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ToDoTask>(sql, new
            {
                Id = id,
                entity.Title,
                entity.Description,
                entity.UpdatedAt,
            });
        }

        public async Task<bool> UpdateCompletionStatus(Guid id, bool isCompleted)
        {
            const string sql = @"UPDATE tasks
                                SET is_completed = @IsCompleted
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            int affectedRows = await connection.ExecuteAsync(sql, new { Id = id, IsCompleted = isCompleted });
            return affectedRows > 0;
        }

        public async Task<bool> UpdateImportanceStatus(Guid id, bool isImportant)
        {
            const string sql = @"UPDATE tasks
                                SET is_important = @IsImportant
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            int affectedRows = await connection.ExecuteAsync(sql, new { Id = id, IsImportant = isImportant });
            return affectedRows > 0;
        }

        public async Task<IEnumerable<ToDoTask>> GetImportant()
        {
            const string sql = @"SELECT id, title, description, is_completed, is_deleted, created_at, updated_at, is_important, planned_date, list_id
                                FROM tasks
                                WHERE is_deleted = false
                                AND is_importand = true";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoTask>(sql);
        }

        public async Task<IEnumerable<ToDoTask>> GetByPlannedDate(DateTime date)
        {
            const string sql = @"SELECT  id, title, description, is_completed, is_deleted, created_at, updated_at, is_important, planned_date, list_id
                                FROM tasks
                                WHERE is_deleted = false
                                AND planned_date = @PlannedDate";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoTask>(sql, new { PlannedDate = date });
        }

        public async Task<IEnumerable<ToDoTask>> GetAllWithoutFilters()
        {
            const string sql = @"SELECT id, title, description, is_completed, is_deleted, created_at, updated_at, is_important, planned_date, list_id
                                FROM tasks
                                WHERE is_deleted = false
                                AND list_id IS NULL";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoTask>(sql);
        }

        public async Task<IEnumerable<ToDoTask>> GetPlanned()
        {
            const string sql = @"SELECT  id, title, description, is_completed, is_deleted, created_at, updated_at, is_important, planned_date, list_id
                                FROM tasks
                                WHERE is_deleted = false
                                AND planned_date IS NOT NULL
                                ORDER BY planned_date ASC";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoTask>(sql);
        }
    }
}
