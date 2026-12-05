namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn mối quan hệ giữa đầu sách và tác giả.
    /// </summary>
    public class BookAuthor
    {
        /// <summary>Mã định danh đầu sách trong mối quan hệ.</summary>
        public int BookId { get; set; }

        /// <summary>Mã định danh tác giả trong mối quan hệ.</summary>
        public int AuthorId { get; set; }

        /// <summary>Thứ tự hiển thị của tác giả đối với đầu sách.</summary>
        public short AuthorOrder { get; set; } = 1;

        /// <summary>Vai trò hoặc nội dung đóng góp của tác giả đối với đầu sách.</summary>
        public string? Contribution { get; set; }
    }
}
