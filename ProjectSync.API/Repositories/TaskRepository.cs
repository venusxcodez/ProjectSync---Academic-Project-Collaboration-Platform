using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectSync.API.Data;
using ProjectSync.API.Models;

namespace ProjectSync.API.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _ctx;

        public TaskRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<ProjectTask>> GetAllAsync() =>
            await _ctx.Tasks
                .Include(t => t.Project)
                .Include(t => t.Member)
                .ToListAsync();

        public async Task<IEnumerable<ProjectTask>> GetByProjectAsync(int projectId) =>
            await _ctx.Tasks
                .Include(t => t.Project)
                .Include(t => t.Member)
                .Include(t => t.TaskLogs)
                .Where(t => t.ProjectId == projectId)
                .ToListAsync();

        public async Task<ProjectTask?> GetByIdAsync(int id) =>
            await _ctx.Tasks
                .Include(t => t.Project)
                .Include(t => t.Member)
                .FirstOrDefaultAsync(t => t.TaskId == id);

        public async Task<ProjectTask> CreateAsync(ProjectTask task)
        {
            _ctx.Tasks.Add(task);
            await _ctx.SaveChangesAsync();
            return task;
        }

        public async Task<ProjectTask?> UpdateAsync(int id, ProjectTask updated)
        {
            var existing = await _ctx.Tasks.FindAsync(id);
            if (existing == null) return null;

            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.AssignedTo = updated.AssignedTo;
            existing.Status = updated.Status;
            existing.DueDate = updated.DueDate;

            await _ctx.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _ctx.Tasks.FindAsync(id);
            if (task == null) return false;

            _ctx.Tasks.Remove(task);
            await _ctx.SaveChangesAsync();
            return true;
        }
    }
}
