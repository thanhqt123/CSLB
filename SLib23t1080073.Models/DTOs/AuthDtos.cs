namespace SLib23t1080073.Models.DTOs
{
    /// <summary>
    /// Dữ liệu đầu vào cho chức năng đăng nhập của nhân viên.
    /// </summary>
    public class LoginRequestDto
    {
        /// <summary>Địa chỉ email đăng nhập của nhân viên.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Mật khẩu đăng nhập của nhân viên.</summary>
        public string Password { get; set; } = string.Empty;
    }
}

