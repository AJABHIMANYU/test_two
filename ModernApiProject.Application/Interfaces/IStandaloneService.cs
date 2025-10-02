using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;

namespace ModernApiProject.Application.Interfaces
{
    public interface IStandaloneService
    {
        Task<int> GetDeptCountAsync(int deptId);
        Task<decimal> GetTotalSalaryAsync(int deptId);
        Task<int> GetProjectCountAsync(int deptId);
        Task UpdateDeptSalaryAsync(int deptId, decimal raisePercentage);
        Task AssignProjectAsync(int empId, int projectId);
    }
}