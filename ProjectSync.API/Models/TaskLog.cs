using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectSync.API.Models
{
    public class TaskLog
    {
        [Key]
        public int LogId { get; set; }

        [Required]
        public int TaskId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(TaskId))]
        public ProjectTask? Task { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public Member? Creator { get; set; }
    }
}
