
using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class PublisherRepository : IPublisherRepository
    {
        private readonly DbHelper _dbHelper;

        public PublisherRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<Publisher>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Publishers";
            var result = await connection.QueryAsync<Publisher>(sql);
            return result.ToList();
        }

        public async Task<Publisher?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Publishers WHERE PublisherId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Publisher>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Publisher data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Publishers
                (PublisherName, Address, Phone, Email, Website, IsActive)
                VALUES
                (@PublisherName, @Address, @Phone, @Email, @Website, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Publisher data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE Publishers SET
                PublisherName = @PublisherName,
                Address = @Address,
                Phone = @Phone,
                Email = @Email,
                Website = @Website,
                IsActive = @IsActive
                WHERE PublisherId = @PublisherId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM Publishers WHERE PublisherId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM Books WHERE PublisherId = @Id
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }
    }
}
