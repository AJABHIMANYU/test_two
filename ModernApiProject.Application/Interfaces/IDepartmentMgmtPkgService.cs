using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;

namespace ModernApiProject.Application.Interfaces
{
    public interface IDepartmentMgmtPkgService
    {
        Task LogActionAsync(int deptId, string action, string details, string user);
        Task CreateDepartmentAsync(string deptName, string location);
        Task<DepartmentDto> ReadDepartmentAsync(int deptId);
        Task UpdateDepartmentAsync(int deptId, string deptName, string location);
        Task DeleteDepartmentAsync(int deptId);
    }
}