using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;
using ModernApiProject.Application.Interfaces;

namespace ModernApiProject.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectMgmtPkgController : ControllerBase
    {
        private readonly IProjectMgmtPkgService _projectMgmtPkgService;

        public ProjectMgmtPkgController(IProjectMgmtPkgService projectMgmtPkgService)
        {
            _projectMgmtPkgService = projectMgmtPkgService;
        }

        [HttpPost("log-action")]
        public async Task<IActionResult> LogActionAsync(int projectId, string action, string details, string user)
        {
            await _projectMgmtPkgService.LogActionAsync(projectId, action, details, user);
            return Ok();
        }

        [HttpPost("create-project")]
        public async Task<IActionResult> CreateProjectAsync(string projectName, int deptId)
        {
            await _projectMgmtPkgService.CreateProjectAsync(projectName, deptId);
            return Ok();
        }

        [HttpGet("read-project/{projectId}")]
        public async Task<IActionResult> ReadProjectAsync(int projectId)
        {
            var project = await _projectMgmtPkgService.ReadProjectAsync(projectId);
            return Ok(project);
        }

        [HttpPut("update-project/{projectId}")]
        public async Task<IActionResult> UpdateProjectAsync(int projectId, string projectName, int deptId)
        {
            await _projectMgmtPkgService.UpdateProjectAsync(projectId, projectName, deptId);
            return Ok();
        }

        [HttpDelete("delete-project/{projectId}")]
        public async Task<IActionResult> DeleteProjectAsync(int projectId)
        {
            await _projectMgmtPkgService.DeleteProjectAsync(projectId);
            return Ok();
        }

        [HttpPost("assign-employee-to-project")]
        public async Task<IActionResult> AssignEmployeeToProjectAsync(int empId, int projectId)
        {
            await _projectMgmtPkgService.AssignEmployeeToProjectAsync(empId, projectId);
            return Ok();
        }

        [HttpDelete("remove-employee-from-project")]
        public async Task<IActionResult> RemoveEmployeeFromProjectAsync(int empId, int projectId)
        {
            await _projectMgmtPkgService.RemoveEmployeeFromProjectAsync(empId, projectId);
            return Ok();
        }
    }
}