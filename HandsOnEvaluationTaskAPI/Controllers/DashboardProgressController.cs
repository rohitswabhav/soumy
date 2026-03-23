using HandsOnEvaluationTaskAPI.DTOs;
using HandsOnEvaluationTaskAPI.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HandsOnEvaluationTaskAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardProgressController : ControllerBase
    {
        private readonly IDashboardProgressService _dashboardProgressService;

        public DashboardProgressController(IDashboardProgressService dashboardProgressService)
        {
            _dashboardProgressService = dashboardProgressService;
        }


        [HttpPost("Progress")]
        public async Task<IActionResult> GetProgress()
        {
            try
            {
                var progress = await _dashboardProgressService.GetProgressAsync();
                return Ok(new { Progress = progress });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving progress: {ex.Message}");
            }
        }
    }
}
