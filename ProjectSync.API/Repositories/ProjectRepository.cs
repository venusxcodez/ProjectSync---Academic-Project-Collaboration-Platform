using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectSync.API.Data;
using ProjectSync.API.Models;

namespace ProjectSync.API.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _ctx;

        public ProjectRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<Project>> GetAllAsync() =>
            await _ctx.Projects
                .Include(p => p.Tasks)
                .Include(p => p.ProjectMembers)
                .ToListAsync();

        public async Task<Project?> GetByIdAsync(int id) =>
            await _ctx.Projects
                .Include(p => p.Tasks)
                .Include(p => p.ProjectMembers)
                .FirstOrDefaultAsync(p => p.ProjectId == id);

        public async Task<Project> CreateAsync(Project project)
        {
            _ctx.Projects.Add(project);
            await _ctx.SaveChangesAsync();
            return project;
        }

        public async Task<Project?> UpdateAsync(int id, Project updated)
        {
            var existing = await _ctx.Projects.FindAsync(id);
            if (existing == null) return null;

            existing.Name = updated.Name;
            existing.Description = updated.Description;
            existing.StartDate = updated.StartDate;
            existing.Deadline = updated.Deadline;

            await _ctx.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _ctx.Projects.FindAsync(id);
            if (project == null) return false;

            _ctx.Projects.Remove(project);
            await _ctx.SaveChangesAsync();
            return true;
        }
    }
}
