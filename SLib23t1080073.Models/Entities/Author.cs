namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn thông tin tác giả của sách trong thư viện.
    /// </summary>
    public class Author
    {
        /// <summary>Mã định danh duy nhất của tác giả.</summary>
        public int AuthorId { get; set; }

        /// <summary>Họ tên tác giả.</summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>Thông tin tiểu sử của tác giả.</summary>
        public string? Biography { get; set; }

        /// <summary>Ngày sinh của tác giả.</summary>
        public DateTime? BirthDate { get; set; }

        /// <summary>Ngày mất của tác giả, nếu có.</summary>
        public DateTime? DeathDate { get; set; }

        /// <summary>Trạng thái hoạt động của tác giả.</summary>
        public bool IsActive { get; set; }
    }
}
