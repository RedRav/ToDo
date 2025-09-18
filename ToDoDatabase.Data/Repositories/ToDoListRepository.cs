using Dapper;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Interfaces;
using ToDoDatabase.Data.Models.ToDoList;
using static Dapper.SqlMapper;

namespace ToDoDatabase.Data.Repositories
{
    public class ToDoListRepository : IToDoListRepository
    {
        private readonly string _connectionString;

        public ToDoListRepository(string connectionString)
        {
            _connectionString = connectionString
                ?? throw new ArgumentNullException(nameof(connectionString)); ;
        }

        public async Task<ToDoList?> Create(ToDoList entity)
        {
            const string sql = @"INSERT INTO lists (id, title, created_at, updated_at, is_deleted, group_id)
                                VALUES (@Id, @Title, @CreatedAt, @UpdatedAt, @IsDeleted, @GroupId)
                                RETURNING *";

            await using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QuerySingleAsync<ToDoList?>(sql, entity);
        }

        public async Task<bool> Delete(Guid id)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();
            try
            {
                const string sql = @"UPDATE tasks
                                    SET is_deleted = true,
                                        updated_at = @Time
                                    WHERE list_id = @ListId;
                                    
                                    UPDATE lists
                                    SET is_deleted = true,
                                        updated_at = @Time
                                    WHERE id = @ListId";
                var affected = await connection.ExecuteAsync(sql, new { ListId = id, Time = DateTime.UtcNow }, transaction);

                await transaction.CommitAsync();
                return affected > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<ToDoList>> GetAll(ToDoListPagination pagination)
        {
            const string sql = @"SELECT id, title, created_at, updated_at, group_id
                                FROM lists
                                WHERE is_deleted = false
                                ORDER BY created_at DESC
                                LIMIT @PageSize 
                                OFFSET @Offset";

            using var connection = new NpgsqlConnection(_connectionString);

            var parameters = new
            {
                PageSize = pagination.PageSize, 
                Offset = (pagination.Page - 1) * pagination.PageSize
            };

            return await connection.QueryAsync<ToDoList>(sql, parameters);
        }

        public async Task<ToDoList?> GetById(Guid id)
        {
            const string sql = @"SELECT id, title, created_at, updated_at, group_id
                                FROM lists
                                WHERE id = @Id
                                AND is_deleted = false";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ToDoList>(sql, new { Id = id });
        }

        public async Task<ToDoList?> Update(Guid id, ToDoList entity)
        {
            const string sql = @"UPDATE lists
                                SET title = @Title,
                                    updated_at = @UpdatedAt
                                WHERE id = @Id
                                AND is_deleted = false
                                RETURNING *";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ToDoList>(sql, new
            {
                Id = id,
                entity.Title,
                entity.UpdatedAt,
            });
        }

        public async Task<bool> ChangeGroup(Guid listId, Guid? groupId)
        {
            const string sql = @"UPDATE lists
                                SET group_id = @GroupId,
                                    updated_at = @UpdatedAt
                                WHERE id = @ListId
                                AND is_deleted = false";

            using var connection = new NpgsqlConnection(_connectionString);
            var affected = await connection.ExecuteAsync(sql, new { GroupId = groupId, UpdatedAt = DateTime.UtcNow, ListId = listId });
            return affected > 0;
        }
    }
}
