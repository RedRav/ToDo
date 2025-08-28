using Dapper;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Interfaces;
using ToDoDatabase.Data.Models;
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
            const string sql = @"INSERT INTO lists (id, title, is_deleted)
                                VALUES (@Id, @Title, @IsDeleted)
                                RETURNING *";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QuerySingleAsync<ToDoList>(sql, entity);
        }

        public async Task<bool> Delete(Guid id)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                const string deleteTasksSql = @"UPDATE tasks
                                                SET is_deleted = true
                                                WHERE list_id = @ListId";
                await connection.ExecuteAsync(deleteTasksSql, new { ListId = id }, transaction);

                const string deleteListsSql = @"UPDATE lists
                                                SET is_deleted = true
                                                WHERE id = @Id";
                var affected = await connection.ExecuteAsync(deleteListsSql, new { Id = id }, transaction);

                await transaction.CommitAsync();
                return affected > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<ToDoList>> GetAll()
        {
            const string sql = @"SELECT id, title, is_deleted
                                FROM lists
                                WHERE is_deleted = false";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoList>(sql);
        }

        public async Task<ToDoList?> GetById(Guid id)
        {
            const string sql = @"SELECT id, title, is_deleted
                                FROM lists
                                WHERE id = @Id
                                AND is_deleted = false";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QuerySingleAsync<ToDoList>(sql, new { Id = id });
        }

        public async Task<ToDoList?> Update(Guid id, ToDoList entity)
        {
            const string sql = @"UPDATE lists
                                SET title = @Title
                                WHERE id = @Id
                                AND is_deletd = false
                                RETURNING *";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ToDoList>(sql, new
            {
                Id = id,
                entity.Title
            });
        }
    }
}
