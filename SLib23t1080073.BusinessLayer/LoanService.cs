using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Constant;
using SLib23t1080073.Models.DTOs;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.BusinessLayer
{
    public class LoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IBookCopyRepository _bookCopyRepository;

        public LoanService(
            ILoanRepository loanRepository,
            IMemberRepository memberRepository,
            IBookCopyRepository bookCopyRepository)
        {
            _loanRepository = loanRepository
                ?? throw new Exception("Repository phiếu mượn không được để trống.");
            _memberRepository = memberRepository
                ?? throw new Exception("Repository độc giả không được để trống.");
            _bookCopyRepository = bookCopyRepository
                ?? throw new Exception("Repository bản sao sách không được để trống.");
        }

        public async Task<IList<LoanListItemDto>> ListAsync(string? search = null, string? status = null)
        {
            var loans = await _loanRepository.ListWithDetailsAsync(search, status);
            return loans ?? new List<LoanListItemDto>();
        }

        public async Task<LoanDetailDto?> GetDetailAsync(int loanId)
        {
            if (loanId <= 0)
                throw new Exception("Mã phiếu mượn không hợp lệ.");

            return await _loanRepository.GetDetailAsync(loanId);
        }

        public async Task<IList<MemberLoanInfoDto>> ListMembersForLoanAsync()
        {
            return await _memberRepository.ListWithLoanInfoAsync();
        }

        public async Task<IList<AvailableBookCopyDto>> ListAvailableBookCopiesAsync()
        {
            return await _bookCopyRepository.ListAvailableAsync();
        }

        public async Task<int> CreateLoanAsync(CreateLoanRequestDto request)
        {
            if (request == null)
                throw new Exception("Thông tin phiếu mượn không được để trống.");

            if (request.MemberId <= 0)
                throw new Exception("Vui lòng chọn độc giả mượn sách.");

            var distinctCopyIds = request.BookCopyIds?
                .Where(id => id > 0)
                .Distinct()
                .ToList() ?? new List<int>();

            if (distinctCopyIds.Count == 0)
                throw new Exception("Vui lòng chọn ít nhất một bản sao sách để mượn.");

            var memberInfo = await _memberRepository.GetLoanInfoAsync(request.MemberId);
            if (memberInfo == null)
                throw new Exception("Độc giả không tồn tại trong hệ thống.");

            if (memberInfo.MemberStatus != DatabaseConstant.MEMBERS_MEMBERSTATUS_ACTIVE)
                throw new Exception($"Thẻ độc giả hiện đang ở trạng thái '{memberInfo.MemberStatus}', không thể mượn sách.");

            if (memberInfo.ExpiredAt.HasValue && memberInfo.ExpiredAt.Value.Date < DateTime.Today)
                throw new Exception($"Thẻ độc giả đã hết hạn từ ngày {memberInfo.ExpiredAt.Value:dd/MM/yyyy}, không thể mượn sách.");

            if (!memberInfo.MemberTypeIsActive)
                throw new Exception($"Loại độc giả '{memberInfo.TypeName}' hiện đang ngừng áp dụng.");

            var remainingQuota = memberInfo.MaxActiveLoans - memberInfo.CurrentActiveLoans;
            if (remainingQuota <= 0)
                throw new Exception($"Độc giả đã đạt hạn mức mượn tối đa ({memberInfo.CurrentActiveLoans}/{memberInfo.MaxActiveLoans} cuốn).");

            if (distinctCopyIds.Count > remainingQuota)
                throw new Exception($"Độc giả đang mượn {memberInfo.CurrentActiveLoans}/{memberInfo.MaxActiveLoans} cuốn, chỉ được mượn thêm tối đa {remainingQuota} cuốn.");

            var copies = await _bookCopyRepository.GetByIdsAsync(distinctCopyIds);
            if (copies.Count != distinctCopyIds.Count)
                throw new Exception("Một hoặc nhiều bản sao sách đã chọn không tồn tại.");

            foreach (var copy in copies)
            {
                if (!copy.BookIsActive)
                    throw new Exception($"Đầu sách '{copy.BookTitle}' (mã vạch {copy.Barcode}) hiện đã ngừng lưu hành.");

                if (copy.CopyStatus != DatabaseConstant.BOOKCOPIES_COPYSTATUS_AVAILABLE)
                    throw new Exception($"Bản sao '{copy.Barcode}' ({copy.BookTitle}) đang ở trạng thái '{copy.CopyStatus}', không thể cho mượn.");
            }

            string loanCode;
            if (string.IsNullOrWhiteSpace(request.LoanCode))
            {
                loanCode = await GenerateUniqueLoanCodeAsync();
            }
            else
            {
                loanCode = request.LoanCode.Trim();
                if (loanCode.Length > 30)
                    throw new Exception("Mã phiếu mượn không được vượt quá 30 ký tự.");

                if (await _loanRepository.LoanCodeExistsAsync(loanCode))
                    throw new Exception($"Mã phiếu mượn '{loanCode}' đã tồn tại.");
            }

            var borrowedAt = request.BorrowedAt ?? DateTime.Now;
            var dueAt = request.DueAt ?? borrowedAt.AddDays(memberInfo.LoanPeriodDays);

            if (dueAt <= borrowedAt)
                throw new Exception("Hạn trả sách phải lớn hơn thời điểm mượn.");

            var notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
            if (notes != null && notes.Length > 500)
                throw new Exception("Ghi chú không được vượt quá 500 ký tự.");

            var loan = new Loan
            {
                LoanCode = loanCode,
                MemberId = memberInfo.MemberId,
                EmployeeId = request.EmployeeId,
                BorrowedAt = borrowedAt,
                LoanStatus = DatabaseConstant.LOANS_LOANSTATUS_ACTIVE,
                Notes = notes
            };

            var loanItems = distinctCopyIds.Select(copyId => new LoanItem
            {
                BookCopyId = copyId,
                DueAt = dueAt,
                ReturnedAt = null,
                ItemStatus = DatabaseConstant.LOANITEMS_ITEMSTATUS_BORROWED,
                ReturnCondition = null,
                Notes = null
            }).ToList();

            var loanId = await _loanRepository.CreateLoanWithItemsAsync(loan, loanItems);
            if (loanId <= 0)
                throw new Exception("Lập phiếu mượn không thành công.");

            return loanId;
        }

        public async Task<bool> CancelLoanAsync(int loanId)
        {
            if (loanId <= 0)
                throw new Exception("Mã phiếu mượn không hợp lệ.");

            var result = await _loanRepository.CancelLoanAsync(loanId);
            if (!result)
                throw new Exception("Hủy phiếu mượn không thành công.");

            return true;
        }

        private async Task<string> GenerateUniqueLoanCodeAsync()
        {
            var datePrefix = $"PM-{DateTime.Now:yyyyMMdd}-";
            for (var attempt = 0; attempt < 10; attempt++)
            {
                var suffix = Random.Shared.Next(1000, 9999);
                var candidate = $"{datePrefix}{suffix}";
                if (!await _loanRepository.LoanCodeExistsAsync(candidate))
                    return candidate;
            }

            return $"PM-{DateTime.Now:yyyyMMddHHmmss}";
        }
    }
}

