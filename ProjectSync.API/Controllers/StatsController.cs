using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjectSync.API.Services;

namespace ProjectSync.API.Controllers
{
    [ApiController]
    public class StatsController : ControllerBase
    {
        private readonly IDashboardService _service;

        public StatsController(IDashboardService service) => _service = service;

        [HttpGet("api/dashboard")]
        public async Task<IActionResult> GetDashboard() => Ok(await _service.GetDashboardAsync());

        [HttpGet("api/analytics")]
        public async Task<IActionResult> GetAnalytics() => Ok(await _service.GetAnalyticsAsync());
    }
}
