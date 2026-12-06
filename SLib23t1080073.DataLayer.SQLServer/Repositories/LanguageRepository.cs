
using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class LanguageRepository : ILanguageRepository
    {
        private readonly DbHelper _dbHelper;

        public LanguageRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<Language>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Languages";
            var result = await connection.QueryAsync<Language>(sql);
            return result.ToList();
        }

        public async Task<Language?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Languages WHERE LanguageId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Language>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Language data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Languages
                (LanguageCode, LanguageName, IsActive)
                VALUES
                (@LanguageCode, @LanguageName, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Language data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE Languages SET
                LanguageCode = @LanguageCode,
                LanguageName = @LanguageName,
                IsActive = @IsActive
                WHERE LanguageId = @LanguageId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM Languages WHERE LanguageId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM Books WHERE LanguageId = @Id
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }
    }
}
