using System.Collections.Generic;
using System.Threading.Tasks;
using ProjectSync.API.Models;

namespace ProjectSync.API.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<ProjectTask>> GetAllAsync();
        Task<IEnumerable<ProjectTask>> GetByProjectAsync(int projectId);
        Task<ProjectTask?> GetByIdAsync(int id);
        Task<ProjectTask> CreateAsync(ProjectTask task);
        Task<ProjectTask?> UpdateAsync(int id, ProjectTask task);
        Task<bool> DeleteAsync(int id);
    }
}
