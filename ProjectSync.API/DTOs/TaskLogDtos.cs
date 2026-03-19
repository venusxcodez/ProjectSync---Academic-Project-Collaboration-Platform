using System;

namespace ProjectSync.API.DTOs
{
    public class TaskLogDto
    {
        public int LogId { get; set; }
        public int TaskId { get; set; }
        public string Message { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

    public class CreateTaskLogDto
    {
        public int TaskId { get; set; }
        public string Message { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
    }
}
