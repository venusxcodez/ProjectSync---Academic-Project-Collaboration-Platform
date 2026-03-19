using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectSync.API.Data;
using ProjectSync.API.Models;

namespace ProjectSync.API.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly AppDbContext _ctx;

        public MemberRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<Member>> GetAllAsync() =>
            await _ctx.Members.ToListAsync();

        public async Task<Member?> GetByIdAsync(int id) =>
            await _ctx.Members.FirstOrDefaultAsync(m => m.MemberId == id);

        public async Task<Member> CreateAsync(Member member)
        {
            _ctx.Members.Add(member);
            await _ctx.SaveChangesAsync();
            return member;
        }
    }
}
