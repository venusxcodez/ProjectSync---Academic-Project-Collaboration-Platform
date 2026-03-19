using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjectSync.API.DTOs;
using ProjectSync.API.Services;

namespace ProjectSync.API.Controllers
{
    [ApiController]
    [Route("api/projectmembers")]
    public class ProjectMembersController : ControllerBase
    {
        private readonly IProjectMemberService _service;

        public ProjectMembersController(IProjectMemberService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectMemberDto dto) =>
            Ok(await _service.CreateAsync(dto));

        [HttpGet("{projectId:int}")]
        public async Task<IActionResult> GetByProjectId(int projectId) =>
            Ok(await _service.GetByProjectIdAsync(projectId));
    }
}
