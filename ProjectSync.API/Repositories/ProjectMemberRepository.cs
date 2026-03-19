using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectSync.API.Data;
using ProjectSync.API.Models;

namespace ProjectSync.API.Repositories
{
    public class ProjectMemberRepository : IProjectMemberRepository
    {
        private readonly AppDbContext _ctx;

        public ProjectMemberRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<ProjectMember>> GetByProjectIdAsync(int projectId) =>
            await _ctx.ProjectMembers
                .Include(pm => pm.Member)
                .Where(pm => pm.ProjectId == projectId)
                .ToListAsync();

        public async Task<ProjectMember> CreateAsync(ProjectMember projectMember)
        {
            _ctx.ProjectMembers.Add(projectMember);
            await _ctx.SaveChangesAsync();
            return projectMember;
        }
    }
}
