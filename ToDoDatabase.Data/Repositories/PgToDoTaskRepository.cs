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
                                SET is_deleted = true,
                                    updated_at = @UpdatedAt
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            int affectedRows = await connection.ExecuteAsync(sql, new { entity.Id, UpdatedAt = DateTime.UtcNow });
            return affectedRows > 0;
        }

        public async Task<IEnumerable<ToDoTask>> GetAll(GetTasks getTasks, int page, int pageSize)
        {
            var conditions = new List<string>
            {
                "is_deleted = false"
            };

            var parameters = new DynamicParameters();
            
            if (getTasks.PlannedDate == null && getTasks.WithPlannedDates != true && getTasks.IsImportant == null)
            {
                if (getTasks.ListId == null)
                {
                    conditions.Add("list_id IS NULL");
                }
                else
                {
                    conditions.Add("list_id = @ListId");
                    parameters.Add("ListId", getTasks.ListId);
                }
            }

            if (getTasks.IsImportant != null)
            {
                conditions.Add("is_important = @IsImportant");
                parameters.Add("IsImportant", getTasks.IsImportant);
            }

            if (getTasks.PlannedDate != null)
            {
                conditions.Add("planned_date = @PlannedDate");
                parameters.Add("PlannedDate", getTasks.PlannedDate?.ToDateTime(TimeOnly.MinValue));
            }

            if (getTasks.PlannedDate == null && getTasks.WithPlannedDates == true)
            {
                conditions.Add(@"planned_date IS NOT NULL");
            }

            string whereClause = string.Join(" AND ", conditions);

            string orderBy = getTasks.WithPlannedDates == true && !getTasks.PlannedDate.HasValue
                ? "ORDER BY planned_date ASC"
                : "ORDER BY created_at DESC";

            parameters.Add("PageSize", pageSize);
            parameters.Add("Offset", (page - 1) * pageSize);

            string sql = $@"
                SELECT id, title, description, is_completed, is_deleted, created_at, updated_at, is_important, planned_date, list_id
                FROM tasks
                WHERE {whereClause}
                {orderBy}
                LIMIT @PageSize 
                OFFSET @Offset";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoTask>(sql, parameters);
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
                                SET is_completed = @IsCompleted,
                                    updated_at = @UpdatedAt
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            int affectedRows = await connection.ExecuteAsync(sql, new { Id = id, IsCompleted = isCompleted, UpdatedAt = DateTime.UtcNow });
            return affectedRows > 0;
        }

        public async Task<bool> UpdateImportanceStatus(Guid id, bool isImportant)
        {
            const string sql = @"UPDATE tasks
                                SET is_important = @IsImportant,
                                    updated_at = @UpdatedAt
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            int affectedRows = await connection.ExecuteAsync(sql, new { Id = id, IsImportant = isImportant, UpdatedAt = DateTime.UtcNow });
            return affectedRows > 0;
        }

        public async Task<bool> ChangePlannedDate(Guid id, DateOnly date)
        {
            const string sql = @"UPDATE tasks
                                SET planned_date = @PlannedDate,
                                    updated_at = @UpdatedAt
                                WHERE is_deleted = false
                                AND id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            var affected = await connection.ExecuteAsync(sql, new { Id = id, PlannedDate = date.ToDateTime(TimeOnly.MinValue), UpdatedAt = DateTime.UtcNow });
            return affected > 0;
        }
    }
}
