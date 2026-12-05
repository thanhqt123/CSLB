namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn một phiếu mượn sách của độc giả.
    /// </summary>
    public class Loan
    {
        /// <summary>Mã định danh duy nhất của phiếu mượn.</summary>
        public int LoanId { get; set; }

        /// <summary>Mã phiếu mượn dùng để nhận diện giao dịch.</summary>
        public string LoanCode { get; set; } = string.Empty;

        /// <summary>Mã độc giả thực hiện giao dịch mượn sách.</summary>
        public int MemberId { get; set; }

        /// <summary>Mã nhân viên xử lý phiếu mượn, nếu có.</summary>
        public int? EmployeeId { get; set; }

        /// <summary>Thời điểm lập phiếu mượn sách.</summary>
        public DateTime BorrowedAt { get; set; }

        /// <summary>Trạng thái phiếu mượn: Active, Completed hoặc Cancelled.</summary>
        public string LoanStatus { get; set; } = "Active";

        /// <summary>Ghi chú bổ sung về phiếu mượn.</summary>
        public string? Notes { get; set; }
    }
}
