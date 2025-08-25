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
            const string sql = @"INSERT INTO lists (id, title)
                                VALUES (@Id, @Title)
                                RETURNING *";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QuerySingleAsync<ToDoList>(sql, entity);
        }

        public async Task<bool> Delete(Guid id)
        {
            const string sql = @"DELETE FROM lists
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            int affectedRows = await connection.ExecuteAsync(sql, new { id });
            return affectedRows > 0;
        }

        public async Task<IEnumerable<ToDoList>> GetAll()
        {
            const string sql = @"SELECT id, title
                                FROM lists";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<ToDoList>(sql);
        }

        public async Task<ToDoList?> GetById(Guid id)
        {
            const string sql = @"SELECT id, title
                                FROM lists
                                WHERE id = @Id";

            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QuerySingleAsync<ToDoList>(sql, new { Id = id });
        }

        public async Task<ToDoList?> Update(Guid id, ToDoList entity)
        {
            const string sql = @"UPDATE lists
                                SET title = @Title
                                WHERE id = @Id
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
