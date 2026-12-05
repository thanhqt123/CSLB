namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn thông tin chung của một đầu sách trong thư viện.
    /// Không đại diện cho một bản sao vật lý cụ thể của đầu sách.
    /// </summary>
    public class Book
    {
        /// <summary>Mã định danh duy nhất của đầu sách.</summary>
        public int BookId { get; set; }

        /// <summary>Mã ISBN của sách.</summary>
        public string? ISBN { get; set; }

        /// <summary>Tên chính của sách.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Phụ đề của sách, nếu có.</summary>
        public string? Subtitle { get; set; }

        /// <summary>Mã nhà xuất bản của sách.</summary>
        public int? PublisherId { get; set; }

        /// <summary>Mã ngôn ngữ của sách.</summary>
        public int? LanguageId { get; set; }

        /// <summary>Năm xuất bản của sách.</summary>
        public short? PublicationYear { get; set; }

        /// <summary>Thông tin lần xuất bản hoặc phiên bản của sách.</summary>
        public string? Edition { get; set; }

        /// <summary>Nội dung mô tả sách.</summary>
        public string? Description { get; set; }

        /// <summary>Tổng số trang của sách.</summary>
        public int? PageCount { get; set; }

        /// <summary>Đường dẫn đến hình ảnh bìa sách.</summary>
        public string? CoverImagePath { get; set; }

        /// <summary>Trạng thái hoạt động của đầu sách.</summary>
        public bool IsActive { get; set; }

        /// <summary>Thời điểm tạo thông tin đầu sách.</summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>Thời điểm cập nhật thông tin đầu sách gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
