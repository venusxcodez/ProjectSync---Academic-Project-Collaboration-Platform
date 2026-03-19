using System.Collections.Generic;
using System.Threading.Tasks;
using ProjectSync.API.Models;

namespace ProjectSync.API.Repositories
{
    public interface ITaskLogRepository
    {
        Task<IEnumerable<TaskLog>> GetByTaskIdAsync(int taskId);
        Task<TaskLog> CreateAsync(TaskLog log);
    }
}
