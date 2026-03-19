using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProjectSync.API.DTOs;
using ProjectSync.API.Models;
using ProjectSync.API.Repositories;

namespace ProjectSync.API.Services
{
    public class TaskLogService : ITaskLogService
    {
        private readonly ITaskLogRepository _repo;

        public TaskLogService(ITaskLogRepository repo) => _repo = repo;

        public async Task<IEnumerable<TaskLogDto>> GetByTaskIdAsync(int taskId)
        {
            var logs = await _repo.GetByTaskIdAsync(taskId);
            return logs.Select(MapToDto);
        }

        public async Task<TaskLogDto> CreateAsync(CreateTaskLogDto dto)
        {
            var entity = new TaskLog
            {
                TaskId = dto.TaskId,
                Message = dto.Message,
                CreatedBy = dto.CreatedBy,
                CreatedDate = DateTime.UtcNow
            };
            var created = await _repo.CreateAsync(entity);
            var resolved = (await _repo.GetByTaskIdAsync(dto.TaskId)).First(l => l.LogId == created.LogId);
            return MapToDto(resolved);
        }

        private static TaskLogDto MapToDto(TaskLog log) => new()
        {
            LogId = log.LogId,
            TaskId = log.TaskId,
            Message = log.Message,
            CreatedBy = log.CreatedBy,
            CreatedByName = log.Creator?.Name ?? string.Empty,
            CreatedDate = log.CreatedDate
        };
    }
}
