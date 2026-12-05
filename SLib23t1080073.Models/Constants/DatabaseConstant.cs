namespace SLib23t1080073.Models.Constant
{
    /// <summary>
    /// Khai báo các hằng số tương ứng với những giá trị cố định
    /// được quy định trong các cột của cơ sở dữ liệu LibraryManagementDB.
    /// Tên hằng số tuân theo quy tắc TENBANG_TENCOT_GIATRI.
    /// </summary>
    public static class DatabaseConstant
    {
        /// <summary>
        /// Tình trạng bản sao sách là mới.
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_NEW = "New";

        /// <summary>
        /// Tình trạng bản sao sách là tốt.
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_GOOD = "Good";

        /// <summary>
        /// Tình trạng bản sao sách ở mức trung bình.
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_FAIR = "Fair";

        /// <summary>
        /// Tình trạng bản sao sách bị hư hỏng.
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_DAMAGED = "Damaged";

        /// <summary>
        /// Trạng thái bản sao sách có sẵn để cho mượn.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_AVAILABLE = "Available";

        /// <summary>
        /// Trạng thái bản sao sách đang được mượn.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_ONLOAN = "OnLoan";

        /// <summary>
        /// Trạng thái bản sao sách đang được đặt trước.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_RESERVED = "Reserved";

        /// <summary>
        /// Trạng thái bản sao sách bị mất.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_LOST = "Lost";

        /// <summary>
        /// Trạng thái bản sao sách đã bị loại khỏi lưu thông.
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_WITHDRAWN = "Withdrawn";

        /// <summary>
        /// Giới tính thành viên là nam.
        /// </summary>
        public const string MEMBERS_GENDER_MALE = "Male";

        /// <summary>
        /// Giới tính thành viên là nữ.
        /// </summary>
        public const string MEMBERS_GENDER_FEMALE = "Female";

        /// <summary>
        /// Giới tính thành viên là giới tính khác.
        /// </summary>
        public const string MEMBERS_GENDER_OTHER = "Other";

        /// <summary>
        /// Trạng thái thành viên đang hoạt động.
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Trạng thái thành viên đang bị tạm khóa.
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_SUSPENDED = "Suspended";

        /// <summary>
        /// Trạng thái thành viên đã hết hạn.
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_EXPIRED = "Expired";

        /// <summary>
        /// Trạng thái thành viên đã đóng.
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_CLOSED = "Closed";

        /// <summary>
        /// Trạng thái phiếu mượn đang hoạt động.
        /// </summary>
        public const string LOANS_LOANSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Trạng thái phiếu mượn đã hoàn tất.
        /// </summary>
        public const string LOANS_LOANSTATUS_COMPLETED = "Completed";

        /// <summary>
        /// Trạng thái phiếu mượn đã bị hủy.
        /// </summary>
        public const string LOANS_LOANSTATUS_CANCELLED = "Cancelled";

        /// <summary>
        /// Trạng thái sách đang được mượn và chưa trả.
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_BORROWED = "Borrowed";

        /// <summary>
        /// Trạng thái sách đã được trả.
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_RETURNED = "Returned";

        /// <summary>
        /// Trạng thái sách bị mất trong quá trình mượn.
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_LOST = "Lost";

        /// <summary>
        /// Tình trạng sách khi trả là mới.
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_NEW = "New";

        /// <summary>
        /// Tình trạng sách khi trả là tốt.
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_GOOD = "Good";

        /// <summary>
        /// Tình trạng sách khi trả ở mức trung bình.
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_FAIR = "Fair";

        /// <summary>
        /// Tình trạng sách khi trả bị hư hỏng.
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_DAMAGED = "Damaged";
    }
}