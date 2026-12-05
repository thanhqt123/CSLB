namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn mối quan hệ phân loại giữa đầu sách và danh mục.
    /// </summary>
    public class BookCategory
    {
        /// <summary>Mã định danh đầu sách được phân loại.</summary>
        public int BookId { get; set; }

        /// <summary>Mã định danh danh mục của đầu sách.</summary>
        public int CategoryId { get; set; }
    }
}
