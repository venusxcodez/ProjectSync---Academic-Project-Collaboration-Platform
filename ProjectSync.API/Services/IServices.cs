using System.Collections.Generic;
using System.Threading.Tasks;
using ProjectSync.API.DTOs;

namespace ProjectSync.API.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetByProjectAsync(int projectId);
        Task<TaskDto?> GetByIdAsync(int id);
        Task<TaskDto> CreateAsync(CreateTaskDto dto);
        Task<TaskDto?> UpdateAsync(int id, CreateTaskDto dto);
        Task<bool> DeleteAsync(int id);
    }

    public interface IMemberService
    {
        Task<IEnumerable<MemberDto>> GetAllAsync();
        Task<MemberDto> CreateAsync(CreateMemberDto dto);
    }

    public interface IProjectMemberService
    {
        Task<IEnumerable<ProjectMemberDto>> GetByProjectIdAsync(int projectId);
        Task<ProjectMemberDto> CreateAsync(CreateProjectMemberDto dto);
    }

    public interface ITaskLogService
    {
        Task<IEnumerable<TaskLogDto>> GetByTaskIdAsync(int taskId);
        Task<TaskLogDto> CreateAsync(CreateTaskLogDto dto);
    }

    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync();
        Task<AnalyticsDto> GetAnalyticsAsync();
    }
}
