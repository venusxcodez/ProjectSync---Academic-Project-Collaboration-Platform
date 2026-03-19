using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectSync.API.Models
{
    public enum ProjectTaskStatus
    {
        Pending = 0,
        InProgress = 1,
        Completed = 2
    }

    public class ProjectTask
    {
        [Key]
        public int TaskId { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [ForeignKey("ProjectId")]
        public Project? Project { get; set; }

        [Required]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public int? AssignedTo { get; set; }

        [ForeignKey("AssignedTo")]
        public Member? Member { get; set; }

        public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.Pending;

        public DateTime DueDate { get; set; }

        public ICollection<TaskLog> TaskLogs { get; set; } = new List<TaskLog>();
    }
}
