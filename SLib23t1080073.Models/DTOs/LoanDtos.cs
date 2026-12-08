namespace SLib23t1080073.Models.DTOs
{
    /// <summary>
    /// Thông tin tóm tắt phiếu mượn hiển thị trên trang danh sách.
    /// </summary>
    public class LoanListItemDto
    {
        public int LoanId { get; set; }
        public string LoanCode { get; set; } = string.Empty;
        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string MemberFullName { get; set; } = string.Empty;
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime BorrowedAt { get; set; }
        public string LoanStatus { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public int TotalItems { get; set; }
        public int ReturnedItems { get; set; }
        public int OverdueItems { get; set; }
    }

    /// <summary>
    /// Thông tin chi tiết một bản sao sách trong phiếu mượn.
    /// </summary>
    public class LoanItemDetailDto
    {
        public int LoanItemId { get; set; }
        public int LoanId { get; set; }
        public int BookCopyId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string? ISBN { get; set; }
        public DateTime DueAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public string ItemStatus { get; set; } = string.Empty;
        public string? ReturnCondition { get; set; }
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Thông tin đầy đủ của một phiếu mượn kèm danh sách bản sao mượn.
    /// </summary>
    public class LoanDetailDto
    {
        public int LoanId { get; set; }
        public string LoanCode { get; set; } = string.Empty;
        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string MemberFullName { get; set; } = string.Empty;
        public string MemberTypeName { get; set; } = string.Empty;
        public string? MemberPhone { get; set; }
        public string? MemberEmail { get; set; }
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime BorrowedAt { get; set; }
        public string LoanStatus { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public IList<LoanItemDetailDto> Items { get; set; } = new List<LoanItemDetailDto>();
    }

    /// <summary>
    /// Thông tin độc giả kèm chính sách mượn và số sách đang mượn hiện tại.
    /// </summary>
    public class MemberLoanInfoDto
    {
        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string MemberStatus { get; set; } = string.Empty;
        public DateTime? ExpiredAt { get; set; }
        public int MemberTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public int MaxActiveLoans { get; set; }
        public int LoanPeriodDays { get; set; }
        public bool MemberTypeIsActive { get; set; }
        public int CurrentActiveLoans { get; set; }

        public int RemainingQuota => Math.Max(0, MaxActiveLoans - CurrentActiveLoans);
    }

    /// <summary>
    /// Thông tin bản sao sách vật lý phục vụ chọn mượn.
    /// </summary>
    public class AvailableBookCopyDto
    {
        public int BookCopyId { get; set; }
        public int BookId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public string? ISBN { get; set; }
        public string? LocationName { get; set; }
        public string CopyCondition { get; set; } = string.Empty;
        public string CopyStatus { get; set; } = string.Empty;
        public bool BookIsActive { get; set; }
    }

    /// <summary>
    /// Dữ liệu đầu vào khi lập phiếu mượn mới.
    /// </summary>
    public class CreateLoanRequestDto
    {
        public string? LoanCode { get; set; }
        public int MemberId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime? BorrowedAt { get; set; }
        public DateTime? DueAt { get; set; }
        public string? Notes { get; set; }
        public List<int> BookCopyIds { get; set; } = new List<int>();
    }
}

