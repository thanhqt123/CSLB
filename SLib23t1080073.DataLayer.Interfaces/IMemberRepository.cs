using SLib23t1080073.Models.DTOs;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.DataLayer.Interfaces
{
    public interface IMemberRepository : ICommonRepository<Member>
    {
        Task<IList<MemberLoanInfoDto>> ListWithLoanInfoAsync();
        Task<MemberLoanInfoDto?> GetLoanInfoAsync(int memberId);
    }
}

