
using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DbHelper _dbHelper;

        public CategoryRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<Category>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Categories";
            var result = await connection.QueryAsync<Category>(sql);
            return result.ToList();
        }

        public async Task<Category?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Categories WHERE CategoryId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Category data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Categories
                (CategoryName, ParentCategoryId, Description, IsActive)
                VALUES
                (@CategoryName, @ParentCategoryId, @Description, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Category data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE Categories SET
                CategoryName = @CategoryName,
                ParentCategoryId = @ParentCategoryId,
                Description = @Description,
                IsActive = @IsActive
                WHERE CategoryId = @CategoryId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM Categories WHERE CategoryId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN
                EXISTS (SELECT 1 FROM BookCategories WHERE CategoryId = @Id)
                OR EXISTS (SELECT 1 FROM Categories WHERE ParentCategoryId = @Id)
                THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }
    }
}
