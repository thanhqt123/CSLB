
using System;
using System.ComponentModel.DataAnnotations;

namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn thông tin nhà xuất bản trong hệ thống thư viện.
    /// </summary>
    public class Publisher
    {
        /// <summary>Mã định danh duy nhất của nhà xuất bản.</summary>
        public int PublisherId { get; set; }

        /// <summary>Tên nhà xuất bản.</summary>
        [Required(ErrorMessage = "Tên nhà xuất bản không được để trống.")]
        public string PublisherName { get; set; } = string.Empty;

        /// <summary>Địa chỉ của nhà xuất bản.</summary>
        public string? Address { get; set; }

        /// <summary>Số điện thoại liên hệ của nhà xuất bản.</summary>
        public string? Phone { get; set; }

        /// <summary>Địa chỉ email của nhà xuất bản.</summary>
        public string? Email { get; set; }

        /// <summary>Địa chỉ website của nhà xuất bản.</summary>
        public string? Website { get; set; }

        /// <summary>Trạng thái hoạt động của nhà xuất bản; true là hoạt động.</summary>
        public bool IsActive { get; set; }

        /// <summary>Thời điểm tạo thông tin nhà xuất bản.</summary>
        public DateTime CreatedAt { get; set; }
    }
}
