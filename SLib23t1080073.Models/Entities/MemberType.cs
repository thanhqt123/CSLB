namespace SLib23t1080073.Models.Entities
{
    /// <summary>
    /// Biểu diễn loại độc giả và các giới hạn mượn sách áp dụng cho loại đó.
    /// </summary>
    public class MemberType
    {
        /// <summary>Mã định danh duy nhất của loại độc giả.</summary>
        public int MemberTypeId { get; set; }

        /// <summary>Tên loại độc giả.</summary>
        public string TypeName { get; set; } = string.Empty;

        /// <summary>Số lượng sách được phép mượn đồng thời tối đa.</summary>
        public int MaxActiveLoans { get; set; } = 3;

        /// <summary>Số ngày được phép mượn sách của mỗi lượt mượn.</summary>
        public int LoanPeriodDays { get; set; } = 14;

        /// <summary>Số lần gia hạn mượn tối đa được phép.</summary>
        public int MaxRenewals { get; set; }

        /// <summary>Trạng thái hoạt động của loại độc giả.</summary>
        public bool IsActive { get; set; }
    }
}
