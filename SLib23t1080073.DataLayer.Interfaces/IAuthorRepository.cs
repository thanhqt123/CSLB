
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.Interfaces
{
    public interface IAuthorRepository
    {
        Task<IList<Author>> ListAsync();
        Task<int> AddAsync(Author data);
        Task<bool> UpdateAsync(Author data);
        Task<bool> DeleteAsync(int id);
        Task<bool> InUsedAsync(int id);
    }
}
