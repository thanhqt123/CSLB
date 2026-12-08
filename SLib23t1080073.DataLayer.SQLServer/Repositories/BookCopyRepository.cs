using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Constant;
using SLib23t1080073.Models.DTOs;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class BookCopyRepository : IBookCopyRepository
    {
        private readonly DbHelper _dbHelper;

        public BookCopyRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<BookCopy>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM BookCopies ORDER BY BookCopyId DESC";
            var result = await connection.QueryAsync<BookCopy>(sql);
            return result.ToList();
        }

        public async Task<BookCopy?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM BookCopies WHERE BookCopyId = @Id";
            return await connection.QueryFirstOrDefaultAsync<BookCopy>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(BookCopy data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO BookCopies
                (BookId, Barcode, LocationId, AcquisitionDate, AcquisitionPrice, CopyCondition, CopyStatus, Notes)
                VALUES
                (@BookId, @Barcode, @LocationId, @AcquisitionDate, @AcquisitionPrice, @CopyCondition, @CopyStatus, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(BookCopy data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE BookCopies SET
                BookId = @BookId,
                Barcode = @Barcode,
                LocationId = @LocationId,
                AcquisitionDate = @AcquisitionDate,
                AcquisitionPrice = @AcquisitionPrice,
                CopyCondition = @CopyCondition,
                CopyStatus = @CopyStatus,
                Notes = @Notes
                WHERE BookCopyId = @BookCopyId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM BookCopies WHERE BookCopyId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM LoanItems WHERE BookCopyId = @Id
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<IList<AvailableBookCopyDto>> ListAvailableAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"
                SELECT
                    bc.BookCopyId,
                    bc.BookId,
                    bc.Barcode,
                    b.Title AS BookTitle,
                    b.ISBN,
                    loc.LocationName,
                    bc.CopyCondition,
                    bc.CopyStatus,
                    b.IsActive AS BookIsActive
                FROM BookCopies bc
                INNER JOIN Books b ON b.BookId = bc.BookId
                LEFT JOIN Locations loc ON loc.LocationId = bc.LocationId
                WHERE bc.CopyStatus = @AvailableStatus
                  AND b.IsActive = 1
                  AND NOT EXISTS (
                      SELECT 1
                      FROM LoanItems li
                      WHERE li.BookCopyId = bc.BookCopyId
                        AND li.ItemStatus = @BorrowedStatus
                        AND li.ReturnedAt IS NULL
                  )
                ORDER BY b.Title, bc.Barcode";

            var result = await connection.QueryAsync<AvailableBookCopyDto>(sql, new
            {
                AvailableStatus = DatabaseConstant.BOOKCOPIES_COPYSTATUS_AVAILABLE,
                BorrowedStatus = DatabaseConstant.LOANITEMS_ITEMSTATUS_BORROWED
            });
            return result.ToList();
        }

        public async Task<IList<AvailableBookCopyDto>> GetByIdsAsync(IEnumerable<int> bookCopyIds)
        {
            var ids = bookCopyIds.Distinct().ToArray();
            if (ids.Length == 0)
                return new List<AvailableBookCopyDto>();

            using var connection = _dbHelper.GetConnection();
            var sql = @"
                SELECT
                    bc.BookCopyId,
                    bc.BookId,
                    bc.Barcode,
                    b.Title AS BookTitle,
                    b.ISBN,
                    loc.LocationName,
                    bc.CopyCondition,
                    bc.CopyStatus,
                    b.IsActive AS BookIsActive
                FROM BookCopies bc
                INNER JOIN Books b ON b.BookId = bc.BookId
                LEFT JOIN Locations loc ON loc.LocationId = bc.LocationId
                WHERE bc.BookCopyId IN @Ids";

            var result = await connection.QueryAsync<AvailableBookCopyDto>(sql, new { Ids = ids });
            return result.ToList();
        }
    }
}

