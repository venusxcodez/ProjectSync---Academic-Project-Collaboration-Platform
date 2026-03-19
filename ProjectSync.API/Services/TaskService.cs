using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProjectSync.API.DTOs;
using ProjectSync.API.Models;
using ProjectSync.API.Repositories;

namespace ProjectSync.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;

        public TaskService(ITaskRepository repo) => _repo = repo;

        public async Task<IEnumerable<TaskDto>> GetByProjectAsync(int projectId)
        {
            var tasks = await _repo.GetByProjectAsync(projectId);
            return tasks.Select(MapToDto);
        }

        public async Task<TaskDto?> GetByIdAsync(int id)
        {
            var task = await _repo.GetByIdAsync(id);
            return task == null ? null : MapToDto(task);
        }

        public async Task<TaskDto> CreateAsync(CreateTaskDto dto)
        {
            var status = ParseStatus(dto.Status);

            var task = new ProjectTask
            {
                ProjectId = dto.ProjectId,
                Title = dto.Title,
                Description = dto.Description,
                AssignedTo = dto.AssignedTo,
                Status = status,
                DueDate = dto.DueDate
            };
            var created = await _repo.CreateAsync(task);
            var full = await _repo.GetByIdAsync(created.TaskId);
            return MapToDto(full!);
        }

        public async Task<TaskDto?> UpdateAsync(int id, CreateTaskDto dto)
        {
            var status = ParseStatus(dto.Status);

            var updated = new ProjectTask
            {
                Title = dto.Title,
                Description = dto.Description,
                AssignedTo = dto.AssignedTo,
                Status = status,
                DueDate = dto.DueDate
            };
            var result = await _repo.UpdateAsync(id, updated);
            if (result == null) return null;
            var full = await _repo.GetByIdAsync(result.TaskId);
            return MapToDto(full!);
        }

        public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);

        private static TaskDto MapToDto(ProjectTask t) => new()
        {
            TaskId = t.TaskId,
            ProjectId = t.ProjectId,
            ProjectName = t.Project?.Name ?? string.Empty,
            Title = t.Title,
            Description = t.Description,
            AssignedTo = t.AssignedTo,
            AssignedMemberName = t.Member?.Name ?? string.Empty,
            Status = t.Status == ProjectTaskStatus.InProgress ? "In Progress" : t.Status.ToString(),
            DueDate = t.DueDate
        };

        private static ProjectTaskStatus ParseStatus(string? rawStatus)
        {
            if (string.Equals(rawStatus, "In Progress", StringComparison.OrdinalIgnoreCase))
                return ProjectTaskStatus.InProgress;

            if (!Enum.TryParse<ProjectTaskStatus>(rawStatus, true, out var parsed))
                return ProjectTaskStatus.Pending;

            return parsed;
        }
    }
}
