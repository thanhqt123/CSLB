
using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class MemberTypeRepository : IMemberTypeRepository
    {
        private readonly DbHelper _dbHelper;

        public MemberTypeRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<MemberType>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM MemberTypes";
            var result = await connection.QueryAsync<MemberType>(sql);
            return result.ToList();
        }

        public async Task<MemberType?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM MemberTypes WHERE MemberTypeId = @Id";
            return await connection.QueryFirstOrDefaultAsync<MemberType>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(MemberType data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO MemberTypes
                (TypeName, MaxActiveLoans, LoanPeriodDays, MaxRenewals, IsActive)
                VALUES
                (@TypeName, @MaxActiveLoans, @LoanPeriodDays, @MaxRenewals, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(MemberType data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE MemberTypes SET
                TypeName = @TypeName,
                MaxActiveLoans = @MaxActiveLoans,
                LoanPeriodDays = @LoanPeriodDays,
                MaxRenewals = @MaxRenewals,
                IsActive = @IsActive
                WHERE MemberTypeId = @MemberTypeId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM MemberTypes WHERE MemberTypeId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM Members WHERE MemberTypeId = @Id
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }
    }
}
