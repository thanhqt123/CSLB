
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SLib23t1080073.DataLayer.Interfaces
{
    public interface ICommonRepository<T>
    {
        Task<IList<T>> ListAsync();
        Task<T?> GetAsync(int id);
        Task<int> AddAsync(T data);
        Task<bool> UpdateAsync(T data);
        Task<bool> DeleteAsync(int id);
        Task<bool> InUsedAsync(int id);
    }
}
