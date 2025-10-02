using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProject.Domain.Entities;

namespace ModernApiProject.Domain.Repositories
{
    public interface IEmployeeProjectRepository
    {
        Task<EmployeeProject> GetByIdAsync(int empId, int projectId);
        Task<IEnumerable<EmployeeProject>> GetAllAsync();
        Task AddAsync(EmployeeProject employeeProject);
        Task UpdateAsync(EmployeeProject employeeProject);
        Task DeleteAsync(int empId, int projectId);
    }
}