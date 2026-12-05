namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn thông tin độc giả đăng ký sử dụng dịch vụ thư viện.
    /// </summary>
    public class Member
    {
        /// <summary>Mã định danh duy nhất của độc giả.</summary>
        public int MemberId { get; set; }

        /// <summary>Mã độc giả dùng để nhận diện độc giả trong hệ thống.</summary>
        public string MemberCode { get; set; } = string.Empty;

        /// <summary>Mã loại độc giả.</summary>
        public int MemberTypeId { get; set; }

        /// <summary>Họ và tên đầy đủ của độc giả.</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>Ngày sinh của độc giả.</summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>Giới tính: Male, Female, Other hoặc null.</summary>
        public string? Gender { get; set; }

        /// <summary>Địa chỉ email của độc giả.</summary>
        public string? Email { get; set; }

        /// <summary>Số điện thoại của độc giả.</summary>
        public string? Phone { get; set; }

        /// <summary>Địa chỉ nơi ở của độc giả.</summary>
        public string? Address { get; set; }

        /// <summary>Cơ quan, trường học hoặc tổ chức mà độc giả trực thuộc.</summary>
        public string? Organization { get; set; }

        /// <summary>Thời điểm độc giả đăng ký vào thư viện.</summary>
        public DateTime RegisteredAt { get; set; }

        /// <summary>Ngày hết hạn thẻ độc giả, nếu có.</summary>
        public DateTime? ExpiredAt { get; set; }

        /// <summary>Trạng thái độc giả: Active, Suspended, Expired hoặc Closed.</summary>
        public string MemberStatus { get; set; } = "Active";

        /// <summary>Ghi chú bổ sung về độc giả.</summary>
        public string? Notes { get; set; }
    }
}
