
using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly DbHelper _dbHelper;

        public LocationRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<Location>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Locations";
            var result = await connection.QueryAsync<Location>(sql);
            return result.ToList();
        }

        public async Task<Location?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Locations WHERE LocationId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Location>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Location data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Locations
                (LocationCode, LocationName, Floor, Room, Shelf, Description, IsActive)
                VALUES
                (@LocationCode, @LocationName, @Floor, @Room, @Shelf, @Description, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Location data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE Locations SET
                LocationCode = @LocationCode,
                LocationName = @LocationName,
                Floor = @Floor,
                Room = @Room,
                Shelf = @Shelf,
                Description = @Description,
                IsActive = @IsActive
                WHERE LocationId = @LocationId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM Locations WHERE LocationId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM BookCopies WHERE LocationId = @Id
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }
    }
}
