using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjectSync.API.DTOs;
using ProjectSync.API.Services;

namespace ProjectSync.API.Controllers
{
    [ApiController]
    [Route("api/tasklogs")]
    public class TaskLogsController : ControllerBase
    {
        private readonly ITaskLogService _service;

        public TaskLogsController(ITaskLogService service) => _service = service;

        [HttpGet("{taskId:int}")]
        public async Task<IActionResult> GetByTaskId(int taskId) =>
            Ok(await _service.GetByTaskIdAsync(taskId));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskLogDto dto) =>
            Ok(await _service.CreateAsync(dto));
    }
}
