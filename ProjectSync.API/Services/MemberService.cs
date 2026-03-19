using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProjectSync.API.DTOs;
using ProjectSync.API.Models;
using ProjectSync.API.Repositories;

namespace ProjectSync.API.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _repo;

        public MemberService(IMemberRepository repo) => _repo = repo;

        public async Task<IEnumerable<MemberDto>> GetAllAsync()
        {
            var members = await _repo.GetAllAsync();
            return members.Select(m => new MemberDto
            {
                MemberId = m.MemberId,
                Name = m.Name,
                Email = m.Email
            });
        }

        public async Task<MemberDto> CreateAsync(CreateMemberDto dto)
        {
            var member = new Member
            {
                Name = dto.Name,
                Email = dto.Email
            };
            var created = await _repo.CreateAsync(member);
            return new MemberDto
            {
                MemberId = created.MemberId,
                Name = created.Name,
                Email = created.Email
            };
        }
    }
}
