using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Application.DTOs;

namespace ModernApiProject.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentMgmtPkgController : ControllerBase
    {
        private readonly IDepartmentMgmtPkgService _departmentMgmtPkgService;

        public DepartmentMgmtPkgController(IDepartmentMgmtPkgService departmentMgmtPkgService)
        {
            _departmentMgmtPkgService = departmentMgmtPkgService;
        }

        [HttpPost("log-action")]
        public async Task<IActionResult> LogActionAsync(int deptId, string action, string details, string user)
        {
            await _departmentMgmtPkgService.LogActionAsync(deptId, action, details, user);
            return Ok();
        }

        [HttpPost("create-department")]
        public async Task<IActionResult> CreateDepartmentAsync(string deptName, string location)
        {
            await _departmentMgmtPkgService.CreateDepartmentAsync(deptName, location);
            return Ok();
        }

        [HttpGet("read-department/{deptId}")]
        public async Task<IActionResult> ReadDepartmentAsync(int deptId)
        {
            var department = await _departmentMgmtPkgService.ReadDepartmentAsync(deptId);
            return Ok(department);
        }

        [HttpPut("update-department/{deptId}")]
        public async Task<IActionResult> UpdateDepartmentAsync(int deptId, string deptName, string location)
        {
            await _departmentMgmtPkgService.UpdateDepartmentAsync(deptId, deptName, location);
            return Ok();
        }

        [HttpDelete("delete-department/{deptId}")]
        public async Task<IActionResult> DeleteDepartmentAsync(int deptId)
        {
            await _departmentMgmtPkgService.DeleteDepartmentAsync(deptId);
            return Ok();
        }
    }
}