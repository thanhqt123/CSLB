using SLib23t1080073.Models.DTOs;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.Interfaces
{
    public interface ILoanRepository : ICommonRepository<Loan>
    {
        Task<IList<LoanListItemDto>> ListWithDetailsAsync(string? search = null, string? status = null);
        Task<LoanDetailDto?> GetDetailAsync(int loanId);
        Task<bool> LoanCodeExistsAsync(string loanCode);
        Task<int> CreateLoanWithItemsAsync(Loan loan, IList<LoanItem> items);
        Task<bool> CancelLoanAsync(int loanId);
    }
}

