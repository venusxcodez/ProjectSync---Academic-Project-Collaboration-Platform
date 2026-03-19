using System.Collections.Generic;
using System.Threading.Tasks;
using ProjectSync.API.DTOs;

namespace ProjectSync.API.Services
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectDto>> GetAllAsync();
        Task<ProjectDto?> GetByIdAsync(int id);
        Task<ProjectDto> CreateAsync(CreateProjectDto dto);
        Task<ProjectDto?> UpdateAsync(int id, CreateProjectDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
