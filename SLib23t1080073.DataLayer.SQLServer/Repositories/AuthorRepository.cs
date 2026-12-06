
using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly DbHelper _dbHelper;

        public AuthorRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<Author>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Authors";
            var result = await connection.QueryAsync<Author>(sql);
            return result.ToList();
        }

        public async Task<Author?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Authors WHERE AuthorId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Author>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Author data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Authors
                (AuthorName, Biography, BirthDate, DeathDate, IsActive)
                VALUES
                (@AuthorName, @Biography, @BirthDate, @DeathDate, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Author data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE Authors SET
                AuthorName = @AuthorName,
                Biography = @Biography,
                BirthDate = @BirthDate,
                DeathDate = @DeathDate,
                IsActive = @IsActive
                WHERE AuthorId = @AuthorId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM Authors WHERE AuthorId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM BookAuthors WHERE AuthorId = @Id
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }
    }
}
