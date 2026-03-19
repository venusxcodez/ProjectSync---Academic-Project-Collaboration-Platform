using System.Collections.Generic;
using System.Threading.Tasks;
using ProjectSync.API.Models;

namespace ProjectSync.API.Repositories
{
    public interface IProjectMemberRepository
    {
        Task<IEnumerable<ProjectMember>> GetByProjectIdAsync(int projectId);
        Task<ProjectMember> CreateAsync(ProjectMember projectMember);
    }
}
