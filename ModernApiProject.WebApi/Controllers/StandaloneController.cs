using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ModernApiProject.Application.Interfaces;

namespace ModernApiProject.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandaloneController : ControllerBase
    {
        private readonly IStandaloneService _standaloneService;

        public StandaloneController(IStandaloneService standaloneService)
        {
            _standaloneService = standaloneService;
        }

        [HttpGet("GetDeptCount/{deptId}")]
        public async Task<IActionResult> GetDeptCount(int deptId)
        {
            var count = await _standaloneService.GetDeptCountAsync(deptId);
            return Ok(count);
        }

        [HttpGet("GetTotalSalary/{deptId}")]
        public async Task<IActionResult> GetTotalSalary(int deptId)
        {
            var totalSalary = await _standaloneService.GetTotalSalaryAsync(deptId);
            return Ok(totalSalary);
        }

        [HttpGet("GetProjectCount/{deptId}")]
        public async Task<IActionResult> GetProjectCount(int deptId)
        {
            var projectCount = await _standaloneService.GetProjectCountAsync(deptId);
            return Ok(projectCount);
        }

        [HttpPut("UpdateDeptSalary")]
        public async Task<IActionResult> UpdateDeptSalary(int deptId, decimal raisePercentage)
        {
            await _standaloneService.UpdateDeptSalaryAsync(deptId, raisePercentage);
            return NoContent();
        }

        [HttpPost("AssignProject")]
        public async Task<IActionResult> AssignProject(int empId, int projectId)
        {
            await _standaloneService.AssignProjectAsync(empId, projectId);
            return NoContent();
        }
    }
}