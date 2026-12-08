using Dapper;
using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Constant;
using SLib23t1080073.Models.DTOs;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.SQLServer.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly DbHelper _dbHelper;

        public MemberRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IList<Member>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Members ORDER BY MemberId DESC";
            var result = await connection.QueryAsync<Member>(sql);
            return result.ToList();
        }

        public async Task<Member?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "SELECT * FROM Members WHERE MemberId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Member>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Member data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Members
                (MemberCode, MemberTypeId, FullName, DateOfBirth, Gender, Email, Phone, Address, Organization, RegisteredAt, ExpiredAt, MemberStatus, Notes)
                VALUES
                (@MemberCode, @MemberTypeId, @FullName, @DateOfBirth, @Gender, @Email, @Phone, @Address, @Organization, @RegisteredAt, @ExpiredAt, @MemberStatus, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Member data)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"UPDATE Members SET
                MemberCode = @MemberCode,
                MemberTypeId = @MemberTypeId,
                FullName = @FullName,
                DateOfBirth = @DateOfBirth,
                Gender = @Gender,
                Email = @Email,
                Phone = @Phone,
                Address = @Address,
                Organization = @Organization,
                ExpiredAt = @ExpiredAt,
                MemberStatus = @MemberStatus,
                Notes = @Notes
                WHERE MemberId = @MemberId";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = "DELETE FROM Members WHERE MemberId = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM Loans WHERE MemberId = @Id
            ) THEN 1 ELSE 0 END AS bit)";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<IList<MemberLoanInfoDto>> ListWithLoanInfoAsync()
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"
                SELECT
                    m.MemberId,
                    m.MemberCode,
                    m.FullName,
                    m.MemberStatus,
                    m.ExpiredAt,
                    m.MemberTypeId,
                    mt.TypeName,
                    mt.MaxActiveLoans,
                    mt.LoanPeriodDays,
                    mt.IsActive AS MemberTypeIsActive,
                    (
                        SELECT COUNT(*)
                        FROM LoanItems li
                        INNER JOIN Loans l ON l.LoanId = li.LoanId
                        WHERE l.MemberId = m.MemberId
                          AND l.LoanStatus = @ActiveLoanStatus
                          AND li.ItemStatus = @BorrowedItemStatus
                          AND li.ReturnedAt IS NULL
                    ) AS CurrentActiveLoans
                FROM Members m
                INNER JOIN MemberTypes mt ON mt.MemberTypeId = m.MemberTypeId
                ORDER BY
                    CASE WHEN m.MemberStatus = @ActiveMemberStatus THEN 0 ELSE 1 END,
                    m.FullName";

            var result = await connection.QueryAsync<MemberLoanInfoDto>(sql, new
            {
                ActiveLoanStatus = DatabaseConstant.LOANS_LOANSTATUS_ACTIVE,
                BorrowedItemStatus = DatabaseConstant.LOANITEMS_ITEMSTATUS_BORROWED,
                ActiveMemberStatus = DatabaseConstant.MEMBERS_MEMBERSTATUS_ACTIVE
            });
            return result.ToList();
        }

        public async Task<MemberLoanInfoDto?> GetLoanInfoAsync(int memberId)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"
                SELECT
                    m.MemberId,
                    m.MemberCode,
                    m.FullName,
                    m.MemberStatus,
                    m.ExpiredAt,
                    m.MemberTypeId,
                    mt.TypeName,
                    mt.MaxActiveLoans,
                    mt.LoanPeriodDays,
                    mt.IsActive AS MemberTypeIsActive,
                    (
                        SELECT COUNT(*)
                        FROM LoanItems li
                        INNER JOIN Loans l ON l.LoanId = li.LoanId
                        WHERE l.MemberId = m.MemberId
                          AND l.LoanStatus = @ActiveLoanStatus
                          AND li.ItemStatus = @BorrowedItemStatus
                          AND li.ReturnedAt IS NULL
                    ) AS CurrentActiveLoans
                FROM Members m
                INNER JOIN MemberTypes mt ON mt.MemberTypeId = m.MemberTypeId
                WHERE m.MemberId = @MemberId";

            return await connection.QueryFirstOrDefaultAsync<MemberLoanInfoDto>(sql, new
            {
                MemberId = memberId,
                ActiveLoanStatus = DatabaseConstant.LOANS_LOANSTATUS_ACTIVE,
                BorrowedItemStatus = DatabaseConstant.LOANITEMS_ITEMSTATUS_BORROWED
            });
        }
    }
}

