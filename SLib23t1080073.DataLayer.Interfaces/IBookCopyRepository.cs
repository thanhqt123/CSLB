using SLib23t1080073.Models.DTOs;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.Interfaces
{
    public interface IBookCopyRepository : ICommonRepository<BookCopy>
    {
        Task<IList<AvailableBookCopyDto>> ListAvailableAsync();
        Task<IList<AvailableBookCopyDto>> GetByIdsAsync(IEnumerable<int> bookCopyIds);
    }
}

