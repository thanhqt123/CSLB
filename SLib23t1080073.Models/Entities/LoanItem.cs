namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn một bản sao sách trong chi tiết phiếu mượn.
    /// </summary>
    public class LoanItem
    {
        /// <summary>Mã định danh duy nhất của chi tiết phiếu mượn.</summary>
        public int LoanItemId { get; set; }

        /// <summary>Mã phiếu mượn chứa chi tiết này.</summary>
        public int LoanId { get; set; }

        /// <summary>Mã bản sao sách được mượn.</summary>
        public int BookCopyId { get; set; }

        /// <summary>Thời hạn phải trả bản sao sách.</summary>
        public DateTime DueAt { get; set; }

        /// <summary>Thời điểm trả sách thực tế; null khi chưa trả.</summary>
        public DateTime? ReturnedAt { get; set; }

        /// <summary>Trạng thái mượn trả: Borrowed, Returned hoặc Lost.</summary>
        public string ItemStatus { get; set; } = "Borrowed";

        /// <summary>Tình trạng vật lý khi trả: New, Good, Fair hoặc Damaged.</summary>
        public string? ReturnCondition { get; set; }

        /// <summary>Ghi chú bổ sung về chi tiết mượn trả sách.</summary>
        public string? Notes { get; set; }
    }
}
