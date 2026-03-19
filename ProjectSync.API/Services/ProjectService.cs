using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProjectSync.API.DTOs;
using ProjectSync.API.Models;
using ProjectSync.API.Repositories;

namespace ProjectSync.API.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repo;

        public ProjectService(IProjectRepository repo) => _repo = repo;

        public async Task<IEnumerable<ProjectDto>> GetAllAsync()
        {
            var projects = await _repo.GetAllAsync();
            return projects.Select(MapToDto);
        }

        public async Task<ProjectDto?> GetByIdAsync(int id)
        {
            var project = await _repo.GetByIdAsync(id);
            return project == null ? null : MapToDto(project);
        }

        public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
        {
            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                Deadline = dto.Deadline
            };
            var created = await _repo.CreateAsync(project);
            return MapToDto(created);
        }

        public async Task<ProjectDto?> UpdateAsync(int id, CreateProjectDto dto)
        {
            var updated = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                Deadline = dto.Deadline
            };
            var result = await _repo.UpdateAsync(id, updated);
            return result == null ? null : MapToDto(result);
        }

        public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);

        private static ProjectDto MapToDto(Project p)
        {
            var total = p.Tasks?.Count ?? 0;
            var completed = p.Tasks?.Count(t => t.Status == Models.ProjectTaskStatus.Completed) ?? 0;
            return new ProjectDto
            {
                ProjectId = p.ProjectId,
                Name = p.Name,
                Description = p.Description,
                StartDate = p.StartDate,
                Deadline = p.Deadline,
                TotalTasks = total,
                CompletedTasks = completed,
                CompletionPercent = total == 0 ? 0 : Math.Round((double)completed / total * 100, 1)
            };
        }
    }
}
