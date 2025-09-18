using Dapper;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Interfaces;
using ToDoDatabase.Data.Models.ToDoGroup;
using static Dapper.SqlMapper;

namespace ToDoDatabase.Data.Repositories
{
    public class ToDoGroupRepository : IToDoGroupRepository
    {
        private readonly string _connectionString;

        public ToDoGroupRepository(string connectionString)
        {
            _connectionString = connectionString
                ?? throw new ArgumentNullException(nameof(connectionString));
        }
        public async Task<ToDoGroup?> Create(ToDoGroup entity)
        {
            const string sql = @"INSERT INTO groups (id, title, created_at, updated_at, is_deleted)
                                VALUES (@Id, @Title, @CreatedAt, @UpdatedAt, @IsDeleted)
                                RETURNING *";

            await using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstAsync<ToDoGroup?>(sql, entity);
        }

        public async Task<bool> Delete(Guid id)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();
            try
            {
                const string sql = @"UPDATE lists
                                    SET updated_at = @Time,
                                        group_id = null
                                    WHERE group_id = @GroupId;
                                    
                                    UPDATE groups
                                    SET is_deleted = true,
                                        updated_at = @Time
                                    WHERE id = @GroupId";
                var affected = await connection.ExecuteAsync(sql, new { GroupId = id, Time = DateTime.UtcNow }, transaction);

                await transaction.CommitAsync();
                return affected > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<ToDoGroup>> GetAll()
        {
            const string sql = @"SELECT id, title, created_at, updated_at
                                FROM groups
                                WHERE is_deleted = false";

            await using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoGroup>(sql);
        }

        public async Task<ToDoGroup?> GetById(Guid id)
        {
            const string sql = @"SELECT id, title, created_at, updated_at
                                FROM groups
                                WHERE id = @GroupId
                                AND is_deleted = false";

            await using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ToDoGroup>(sql, new { GroupId = id });
        }

        public async Task<ToDoGroup?> Update(Guid id, ToDoGroup entity)
        {
            const string sql = @"UPDATE groups
                                SET title = @Title,
                                    updated_at = @UpdatedAt
                                WHERE id = @Id
                                AND is_deleted = false
                                RETURNING *";

            await using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ToDoGroup>(sql, new { Id = id, entity.Title, entity.UpdatedAt });
        }
    }
}
