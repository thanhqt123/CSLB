namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn thông tin nhân viên làm việc tại thư viện.
    /// </summary>
    public class Employee
    {
        /// <summary>Mã định danh duy nhất của nhân viên.</summary>
        public int EmployeeId { get; set; }

        /// <summary>Tên của nhân viên.</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>Họ của nhân viên.</summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>Ngày sinh của nhân viên.</summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>Địa chỉ email của nhân viên.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Số điện thoại của nhân viên.</summary>
        public string? Phone { get; set; }

        /// <summary>Địa chỉ nơi ở của nhân viên.</summary>
        public string? Address { get; set; }

        /// <summary>
        /// Mật khẩu theo cấu trúc hiện tại của CSDL.
        /// Trong ứng dụng thực tế, nên lưu mật khẩu dưới dạng hash an toàn.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>Trạng thái làm việc của nhân viên.</summary>
        public bool IsWorking { get; set; }
    }
}
