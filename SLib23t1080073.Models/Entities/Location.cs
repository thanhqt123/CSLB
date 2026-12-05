namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn vị trí lưu trữ sách trong thư viện.
    /// </summary>
    public class Location
    {
        /// <summary>Mã định danh duy nhất của vị trí lưu trữ.</summary>
        public int LocationId { get; set; }

        /// <summary>Mã vị trí dùng để nhận diện vị trí lưu trữ.</summary>
        public string LocationCode { get; set; } = string.Empty;

        /// <summary>Tên vị trí lưu trữ.</summary>
        public string LocationName { get; set; } = string.Empty;

        /// <summary>Tầng đặt vị trí lưu trữ.</summary>
        public string? Floor { get; set; }

        /// <summary>Phòng đặt vị trí lưu trữ.</summary>
        public string? Room { get; set; }

        /// <summary>Kệ sách tại vị trí lưu trữ.</summary>
        public string? Shelf { get; set; }

        /// <summary>Mô tả bổ sung về vị trí lưu trữ.</summary>
        public string? Description { get; set; }

        /// <summary>Trạng thái hoạt động của vị trí lưu trữ.</summary>
        public bool IsActive { get; set; }
    }
}
