using System;
using System.Linq;
using System.Threading.Tasks;
using ProjectSync.API.DTOs;
using ProjectSync.API.Models;
using ProjectSync.API.Repositories;

namespace ProjectSync.API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IProjectRepository _projectRepo;
        private readonly ITaskRepository _taskRepo;
        private readonly IMemberRepository _memberRepo;

        public DashboardService(
            IProjectRepository projectRepo,
            ITaskRepository taskRepo,
            IMemberRepository memberRepo)
        {
            _projectRepo = projectRepo;
            _taskRepo = taskRepo;
            _memberRepo = memberRepo;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var projects = await _projectRepo.GetAllAsync();
            var tasks = await _taskRepo.GetAllAsync();
            var taskList = tasks.ToList();

            int total = taskList.Count;
            int completed = taskList.Count(t => t.Status == Models.ProjectTaskStatus.Completed);
            int pending = taskList.Count(t => t.Status == Models.ProjectTaskStatus.Pending);
            int inProgress = taskList.Count(t => t.Status == Models.ProjectTaskStatus.InProgress);

            return new DashboardDto
            {
                TotalProjects = projects.Count(),
                TotalTasks = total,
                CompletedTasks = completed,
                PendingTasks = pending,
                InProgressTasks = inProgress,
                OverallCompletion = total == 0 ? 0 : Math.Round((double)completed / total * 100, 1)
            };
        }

        public async Task<AnalyticsDto> GetAnalyticsAsync()
        {
            var projects = (await _projectRepo.GetAllAsync()).ToList();
            var members = (await _memberRepo.GetAllAsync()).ToList();
            var tasks = (await _taskRepo.GetAllAsync()).ToList();

            var projectProgress = projects.Select(p =>
            {
                var ptasks = tasks.Where(t => t.ProjectId == p.ProjectId).ToList();
                var total = ptasks.Count;
                var comp = ptasks.Count(t => t.Status == Models.ProjectTaskStatus.Completed);
                return new ProjectProgressDto
                {
                    ProjectName = p.Name,
                    TotalTasks = total,
                    CompletedTasks = comp,
                    CompletionPercent = total == 0 ? 0 : Math.Round((double)comp / total * 100, 1)
                };
            }).ToList();

            var memberStats = members.Select(m =>
            {
                var mtasks = tasks.Where(t => t.AssignedTo == m.MemberId).ToList();
                return new MemberTaskStatsDto
                {
                    MemberName = m.Name,
                    TasksAssigned = mtasks.Count,
                    TasksCompleted = mtasks.Count(t => t.Status == Models.ProjectTaskStatus.Completed)
                };
            }).ToList();

            return new AnalyticsDto
            {
                ProjectProgress = projectProgress,
                MemberStats = memberStats,
                TotalCompleted = tasks.Count(t => t.Status == Models.ProjectTaskStatus.Completed),
                TotalPending = tasks.Count(t => t.Status == Models.ProjectTaskStatus.Pending),
                TotalInProgress = tasks.Count(t => t.Status == Models.ProjectTaskStatus.InProgress)
            };
        }
    }
}
