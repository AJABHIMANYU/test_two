using System;
using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Application.Services
{
    public class StandaloneService : IStandaloneService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IEmployeeProjectRepository _employeeProjectRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public StandaloneService(IEmployeeRepository employeeRepository, IProjectRepository projectRepository, IEmployeeProjectRepository employeeProjectRepository, IAuditLogRepository auditLogRepository)
        {
            _employeeRepository = employeeRepository;
            _projectRepository = projectRepository;
            _employeeProjectRepository = employeeProjectRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<int> GetDeptCountAsync(int deptId)
        {
            var employees = await _employeeRepository.GetAllAsync();
            return employees.Count(e => e.DepartmentId == deptId);
        }

        public async Task<decimal> GetTotalSalaryAsync(int deptId)
        {
            var employees = await _employeeRepository.GetAllAsync();
            return employees.Where(e => e.DepartmentId == deptId).Sum(e => e.Salary);
        }

        public async Task<int> GetProjectCountAsync(int deptId)
        {
            var projects = await _projectRepository.GetAllAsync();
            return projects.Count(p => p.DeptId == deptId);
        }

        public async Task UpdateDeptSalaryAsync(int deptId, decimal raisePercentage)
        {
            if (raisePercentage < 0)
            {
                throw new ArgumentException("Raise percentage cannot be negative");
            }

            var employees = await _employeeRepository.GetAllAsync();
            foreach (var employee in employees.Where(e => e.DepartmentId == deptId))
            {
                var oldSalary = employee.Salary;
                employee.Salary *= (1 + raisePercentage / 100);
                await _employeeRepository.UpdateAsync(employee);

                var auditLog = new AuditLog
                {
                    EmpId = employee.EmpId,
                    Action = "SALARY_UPDATE",
                    Details = $"Salary changed from {oldSalary} to {employee.Salary}",
                    LogDate = DateTime.UtcNow,
                    LogUser = "system"
                };
                await _auditLogRepository.AddAsync(auditLog);
            }
        }

        public async Task AssignProjectAsync(int empId, int projectId)
        {
            var employeeProject = new EmployeeProject
            {
                EmpId = empId,
                ProjectId = projectId
            };
            await _employeeProjectRepository.AddAsync(employeeProject);
        }
    }
}