using System.Collections.Generic;

namespace ProjectSync.API.DTOs
{
    public class DashboardDto
    {
        public int TotalProjects { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public int InProgressTasks { get; set; }
        public double OverallCompletion { get; set; }
    }

    public class AnalyticsDto
    {
        public List<ProjectProgressDto> ProjectProgress { get; set; } = new();
        public List<MemberTaskStatsDto> MemberStats { get; set; } = new();
        public int TotalCompleted { get; set; }
        public int TotalPending { get; set; }
        public int TotalInProgress { get; set; }
    }

    public class ProjectProgressDto
    {
        public string ProjectName { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public double CompletionPercent { get; set; }
    }

    public class MemberTaskStatsDto
    {
        public string MemberName { get; set; } = string.Empty;
        public int TasksAssigned { get; set; }
        public int TasksCompleted { get; set; }
    }
}
