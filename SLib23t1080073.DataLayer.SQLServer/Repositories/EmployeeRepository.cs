using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DbHelper _dbHelper;

        public EmployeeRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<Employee>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Employees ORDER BY EmployeeId DESC";
            var result = await connection.QueryAsync<Employee>(sql);
            return result.ToList();
        }

        public async Task<Employee?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Employees WHERE EmployeeId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { Id = id });
        }

        public async Task<Employee?> GetByEmailAsync(string email)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT TOP 1 * FROM Employees WHERE Email = @Email";
            return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { Email = email });
        }

        public async Task<int> AddAsync(Employee data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Employees
                (FirstName, LastName, DateOfBirth, Email, Phone, Address, Password, IsWorking)
                VALUES
                (@FirstName, @LastName, @DateOfBirth, @Email, @Phone, @Address, @Password, @IsWorking);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Employee data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE Employees SET
                FirstName = @FirstName,
                LastName = @LastName,
                DateOfBirth = @DateOfBirth,
                Email = @Email,
                Phone = @Phone,
                Address = @Address,
                Password = @Password,
                IsWorking = @IsWorking
                WHERE EmployeeId = @EmployeeId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM Employees WHERE EmployeeId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM Loans WHERE EmployeeId = @Id
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }
    }
}

