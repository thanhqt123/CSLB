using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.Interfaces
{
    public interface IEmployeeRepository : ICommonRepository<Employee>
    {
        Task<Employee?> GetByEmailAsync(string email);
    }
}

