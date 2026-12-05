
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.Interfaces
{
    public interface IPublisherRepository
    {
        Task<IList<Publisher>> ListAsync();
        Task<int> AddAsync(Publisher data);
        Task<bool> UpdateAsync(Publisher data);
        Task<bool> DeleteAsync(int id);
        Task<bool> InUsedAsync(int id);
    }
}
