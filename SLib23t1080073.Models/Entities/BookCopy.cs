namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn một bản sao vật lý của đầu sách trong thư viện.
    /// </summary>
    public class BookCopy
    {
        /// <summary>Mã định danh duy nhất của bản sao sách.</summary>
        public int BookCopyId { get; set; }

        /// <summary>Mã đầu sách mà bản sao thuộc về.</summary>
        public int BookId { get; set; }

        /// <summary>Mã vạch duy nhất dùng để nhận diện bản sao sách.</summary>
        public string Barcode { get; set; } = string.Empty;

        /// <summary>Mã vị trí lưu trữ của bản sao sách.</summary>
        public int? LocationId { get; set; }

        /// <summary>Ngày thư viện tiếp nhận hoặc mua bản sao sách.</summary>
        public DateTime? AcquisitionDate { get; set; }

        /// <summary>Giá mua hoặc giá tiếp nhận bản sao sách.</summary>
        public decimal? AcquisitionPrice { get; set; }

        /// <summary>Tình trạng vật lý: New, Good, Fair hoặc Damaged.</summary>
        public string CopyCondition { get; set; } = "Good";

        /// <summary>Trạng thái bản sao: Available, OnLoan, Reserved, Lost hoặc Withdrawn.</summary>
        public string CopyStatus { get; set; } = "Available";

        /// <summary>Ghi chú bổ sung về bản sao sách.</summary>
        public string? Notes { get; set; }
    }
}
