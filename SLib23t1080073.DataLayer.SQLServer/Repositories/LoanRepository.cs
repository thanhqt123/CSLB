using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Constant;
using SLib23t1080073.Models.DTOs;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly DbHelper _dbHelper;

        public LoanRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<Loan>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Loans ORDER BY BorrowedAt DESC, LoanId DESC";
            var result = await connection.QueryAsync<Loan>(sql);
            return result.ToList();
        }

        public async Task<Loan?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Loans WHERE LoanId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Loan>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Loan data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Loans
                (LoanCode, MemberId, EmployeeId, BorrowedAt, LoanStatus, Notes)
                VALUES
                (@LoanCode, @MemberId, @EmployeeId, @BorrowedAt, @LoanStatus, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Loan data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE Loans SET
                LoanCode = @LoanCode,
                MemberId = @MemberId,
                EmployeeId = @EmployeeId,
                BorrowedAt = @BorrowedAt,
                LoanStatus = @LoanStatus,
                Notes = @Notes
                WHERE LoanId = @LoanId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM Loans WHERE LoanId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM LoanItems WHERE LoanId = @Id
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<IList<LoanListItemDto>> ListWithDetailsAsync(string? search = null, string? status = null)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"
                SELECT
                    l.LoanId,
                    l.LoanCode,
                    l.MemberId,
                    m.MemberCode,
                    m.FullName AS MemberFullName,
                    l.EmployeeId,
                    NULLIF(LTRIM(RTRIM(CONCAT(e.LastName, N' ', e.FirstName))), N'') AS EmployeeName,
                    l.BorrowedAt,
                    l.LoanStatus,
                    l.Notes,
                    COUNT(li.LoanItemId) AS TotalItems,
                    SUM(CASE WHEN li.ItemStatus = @ReturnedStatus THEN 1 ELSE 0 END) AS ReturnedItems,
                    SUM(CASE WHEN li.ItemStatus = @BorrowedStatus AND li.ReturnedAt IS NULL AND li.DueAt < SYSDATETIME() THEN 1 ELSE 0 END) AS OverdueItems
                FROM Loans l
                INNER JOIN Members m ON m.MemberId = l.MemberId
                LEFT JOIN Employees e ON e.EmployeeId = l.EmployeeId
                LEFT JOIN LoanItems li ON li.LoanId = l.LoanId
                WHERE (@Status IS NULL OR @Status = '' OR l.LoanStatus = @Status)
                  AND (
                      @Search IS NULL OR @Search = ''
                      OR l.LoanCode LIKE N'%' + @Search + N'%'
                      OR m.MemberCode LIKE N'%' + @Search + N'%'
                      OR m.FullName LIKE N'%' + @Search + N'%'
                  )
                GROUP BY
                    l.LoanId, l.LoanCode, l.MemberId, m.MemberCode, m.FullName,
                    l.EmployeeId, e.LastName, e.FirstName, l.BorrowedAt, l.LoanStatus, l.Notes
                ORDER BY l.BorrowedAt DESC, l.LoanId DESC";

            var result = await connection.QueryAsync<LoanListItemDto>(sql, new
            {
                Search = search?.Trim(),
                Status = status?.Trim(),
                ReturnedStatus = DatabaseConstant.LOANITEMS_ITEMSTATUS_RETURNED,
                BorrowedStatus = DatabaseConstant.LOANITEMS_ITEMSTATUS_BORROWED
            });
            return result.ToList();
        }

        public async Task<LoanDetailDto?> GetDetailAsync(int loanId)
        {
            using var connection = _dbHelper.GetConnection();
            var headerSql = @"
                SELECT
                    l.LoanId,
                    l.LoanCode,
                    l.MemberId,
                    m.MemberCode,
                    m.FullName AS MemberFullName,
                    mt.TypeName AS MemberTypeName,
                    m.Phone AS MemberPhone,
                    m.Email AS MemberEmail,
                    l.EmployeeId,
                    NULLIF(LTRIM(RTRIM(CONCAT(e.LastName, N' ', e.FirstName))), N'') AS EmployeeName,
                    l.BorrowedAt,
                    l.LoanStatus,
                    l.Notes
                FROM Loans l
                INNER JOIN Members m ON m.MemberId = l.MemberId
                INNER JOIN MemberTypes mt ON mt.MemberTypeId = m.MemberTypeId
                LEFT JOIN Employees e ON e.EmployeeId = l.EmployeeId
                WHERE l.LoanId = @LoanId";

            var detail = await connection.QueryFirstOrDefaultAsync<LoanDetailDto>(headerSql, new { LoanId = loanId });
            if (detail == null)
                return null;

            var itemsSql = @"
                SELECT
                    li.LoanItemId,
                    li.LoanId,
                    li.BookCopyId,
                    bc.Barcode,
                    bc.BookId,
                    b.Title AS BookTitle,
                    b.ISBN,
                    li.DueAt,
                    li.ReturnedAt,
                    li.ItemStatus,
                    li.ReturnCondition,
                    li.Notes
                FROM LoanItems li
                INNER JOIN BookCopies bc ON bc.BookCopyId = li.BookCopyId
                INNER JOIN Books b ON b.BookId = bc.BookId
                WHERE li.LoanId = @LoanId
                ORDER BY li.LoanItemId";

            var items = await connection.QueryAsync<LoanItemDetailDto>(itemsSql, new { LoanId = loanId });
            detail.Items = items.ToList();
            return detail;
        }

        public async Task<bool> LoanCodeExistsAsync(string loanCode)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM Loans WHERE LoanCode = @LoanCode
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { LoanCode = loanCode });
        }

        public async Task<int> CreateLoanWithItemsAsync(Loan loan, IList<LoanItem> items)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                var insertLoanSql = @"INSERT INTO Loans
                    (LoanCode, MemberId, EmployeeId, BorrowedAt, LoanStatus, Notes)
                    VALUES
                    (@LoanCode, @MemberId, @EmployeeId, @BorrowedAt, @LoanStatus, @Notes);
                    SELECT CAST(SCOPE_IDENTITY() AS int);";

                var loanId = await connection.ExecuteScalarAsync<int>(insertLoanSql, loan, transaction);

                var updateCopySql = @"UPDATE BookCopies
                    SET CopyStatus = @OnLoanStatus
                    WHERE BookCopyId = @BookCopyId
                      AND CopyStatus = @AvailableStatus";

                var insertItemSql = @"INSERT INTO LoanItems
                    (LoanId, BookCopyId, DueAt, ReturnedAt, ItemStatus, ReturnCondition, Notes)
                    VALUES
                    (@LoanId, @BookCopyId, @DueAt, NULL, @ItemStatus, NULL, @Notes)";

                foreach (var item in items)
                {
                    var updated = await connection.ExecuteAsync(updateCopySql, new
                    {
                        OnLoanStatus = DatabaseConstant.BOOKCOPIES_COPYSTATUS_ONLOAN,
                        BookCopyId = item.BookCopyId,
                        AvailableStatus = DatabaseConstant.BOOKCOPIES_COPYSTATUS_AVAILABLE
                    }, transaction);

                    if (updated == 0)
                        throw new Exception($"Bản sao sách (ID: {item.BookCopyId}) hiện không còn sẵn sàng để cho mượn.");

                    item.LoanId = loanId;
                    item.ItemStatus = DatabaseConstant.LOANITEMS_ITEMSTATUS_BORROWED;
                    await connection.ExecuteAsync(insertItemSql, item, transaction);
                }

                transaction.Commit();
                return loanId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> CancelLoanAsync(int loanId)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                var status = await connection.QueryFirstOrDefaultAsync<string?>(
                    "SELECT LoanStatus FROM Loans WHERE LoanId = @LoanId",
                    new { LoanId = loanId },
                    transaction);

                if (status == null)
                    throw new Exception("Phiếu mượn không tồn tại.");

                if (status != DatabaseConstant.LOANS_LOANSTATUS_ACTIVE)
                    throw new Exception("Chỉ có thể hủy phiếu mượn đang ở trạng thái hoạt động (Active).");

                var hasProcessedItems = await connection.ExecuteScalarAsync<bool>(
                    @"SELECT CAST(CASE WHEN EXISTS (
                        SELECT 1 FROM LoanItems
                        WHERE LoanId = @LoanId
                          AND ItemStatus <> @BorrowedStatus
                    ) THEN 1 ELSE 0 END AS bit)",
                    new
                    {
                        LoanId = loanId,
                        BorrowedStatus = DatabaseConstant.LOANITEMS_ITEMSTATUS_BORROWED
                    },
                    transaction);

                if (hasProcessedItems)
                    throw new Exception("Không thể hủy phiếu mượn đã có sách được trả hoặc ghi nhận mất.");

                await connection.ExecuteAsync(
                    @"UPDATE BookCopies
                      SET CopyStatus = @AvailableStatus
                      WHERE BookCopyId IN (
                          SELECT BookCopyId FROM LoanItems WHERE LoanId = @LoanId
                      )",
                    new
                    {
                        AvailableStatus = DatabaseConstant.BOOKCOPIES_COPYSTATUS_AVAILABLE,
                        LoanId = loanId
                    },
                    transaction);

                await connection.ExecuteAsync(
                    "DELETE FROM LoanItems WHERE LoanId = @LoanId",
                    new { LoanId = loanId },
                    transaction);

                var updated = await connection.ExecuteAsync(
                    "UPDATE Loans SET LoanStatus = @CancelledStatus WHERE LoanId = @LoanId",
                    new
                    {
                        CancelledStatus = DatabaseConstant.LOANS_LOANSTATUS_CANCELLED,
                        LoanId = loanId
                    },
                    transaction);

                transaction.Commit();
                return updated > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}

