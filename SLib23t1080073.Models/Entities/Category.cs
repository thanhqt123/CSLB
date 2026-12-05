namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn danh mục sách, hỗ trợ phân cấp danh mục cha và danh mục con.
    /// </summary>
    public class Category
    {
        /// <summary>Mã định danh duy nhất của danh mục.</summary>
        public int CategoryId { get; set; }

        /// <summary>Tên danh mục sách.</summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>Mã danh mục cha; null nếu đây là danh mục gốc.</summary>
        public int? ParentCategoryId { get; set; }

        /// <summary>Mô tả nội dung của danh mục.</summary>
        public string? Description { get; set; }

        /// <summary>Trạng thái hoạt động của danh mục.</summary>
        public bool IsActive { get; set; }
    }
}
