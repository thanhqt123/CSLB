namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn ngôn ngữ được sử dụng để phân loại sách.
    /// </summary>
    public class Language
    {
        /// <summary>Mã định danh duy nhất của ngôn ngữ.</summary>
        public int LanguageId { get; set; }

        /// <summary>Mã ngôn ngữ, ví dụ: vi, en.</summary>
        public string LanguageCode { get; set; } = string.Empty;

        /// <summary>Tên đầy đủ của ngôn ngữ.</summary>
        public string LanguageName { get; set; } = string.Empty;

        /// <summary>Trạng thái hoạt động của ngôn ngữ.</summary>
        public bool IsActive { get; set; }
    }
}
