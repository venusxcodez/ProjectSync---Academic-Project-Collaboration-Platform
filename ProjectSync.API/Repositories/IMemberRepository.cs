using System.Collections.Generic;
using System.Threading.Tasks;
using ProjectSync.API.Models;

namespace ProjectSync.API.Repositories
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync();
        Task<Member?> GetByIdAsync(int id);
        Task<Member> CreateAsync(Member member);
    }
}
