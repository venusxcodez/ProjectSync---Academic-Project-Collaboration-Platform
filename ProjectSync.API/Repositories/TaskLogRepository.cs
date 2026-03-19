using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectSync.API.Data;
using ProjectSync.API.Models;

namespace ProjectSync.API.Repositories
{
    public class TaskLogRepository : ITaskLogRepository
    {
        private readonly AppDbContext _ctx;

        public TaskLogRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<TaskLog>> GetByTaskIdAsync(int taskId) =>
            await _ctx.TaskLogs
                .Include(l => l.Creator)
                .Where(l => l.TaskId == taskId)
                .OrderByDescending(l => l.CreatedDate)
                .ToListAsync();

        public async Task<TaskLog> CreateAsync(TaskLog log)
        {
            _ctx.TaskLogs.Add(log);
            await _ctx.SaveChangesAsync();
            return log;
        }
    }
}
