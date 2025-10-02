using System;
using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Application.Services
{
    public class SimpleEmployeeMgmtPkgService : ISimpleEmployeeMgmtPkgService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IEmployeeProjectRepository _employeeProjectRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public SimpleEmployeeMgmtPkgService(IEmployeeRepository employeeRepository, IEmployeeProjectRepository employeeProjectRepository, IAuditLogRepository auditLogRepository)
        {
            _employeeRepository = employeeRepository;
            _employeeProjectRepository = employeeProjectRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task LogActionAsync(int empId, string action, string details, string user)
        {
            var auditLog = new AuditLog
            {
                EmpId = empId,
                Action = action,
                Details = details,
                LogDate = DateTime.UtcNow,
                LogUser = user
            };
            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task CreateEmployeeAsync(string name, decimal salary, int deptId)
        {
            var employee = new Employee
            {
                Name = name,
                Salary = salary,
                DepartmentId = deptId
            };
            await _employeeRepository.AddAsync(employee);
            await LogActionAsync(employee.EmpId, "CREATE", $"Created employee {name} with salary {salary}", "SYSTEM");
        }

        public async Task<EmployeeDto> ReadEmployeeAsync(int empId)
        {
            var employee = await _employeeRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                throw new Exception($"Employee ID {empId} not found");
            }
            return new EmployeeDto
            {
                EmpId = employee.EmpId,
                Name = employee.Name,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId
            };
        }

        public async Task UpdateEmployeeAsync(int empId, string name, int deptId)
        {
            var employee = await _employeeRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                throw new Exception($"Employee ID {empId} not found");
            }
            employee.Name = name;
            employee.DepartmentId = deptId;
            await _employeeRepository.UpdateAsync(employee);
            await LogActionAsync(empId, "UPDATE", $"Updated name to {name} and department to {deptId}", "SYSTEM");
        }

        public async Task DeleteEmployeeAsync(int empId)
        {
            await _employeeProjectRepository.DeleteAsync(empId, 0); // Assuming 0 deletes all projects for the employee
            await _employeeRepository.DeleteAsync(empId);
            await LogActionAsync(empId, "DELETE", "Deleted employee", "SYSTEM");
        }

        public async Task GiveRaiseAsync(int empId, decimal raiseAmount, string user)
        {
            if (raiseAmount < 0)
            {
                throw new Exception("Raise amount cannot be negative");
            }
            var employee = await _employeeRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                await LogActionAsync(empId, "ERROR", $"Employee ID {empId} not found", user);
                throw new Exception($"Employee ID {empId} not found");
            }
            employee.Salary += raiseAmount;
            await _employeeRepository.UpdateAsync(employee);
            await LogActionAsync(empId, "RAISE", $"Raised salary for {employee.Name} by {raiseAmount}", user);
        }

        public async Task<decimal> CalculateBonusAsync(int empId)
        {
            var employee = await _employeeRepository.GetByIdAsync(empId);
            if (employee == null)
            {
                return 0;
            }
            var bonus = Math.Min(employee.Salary * 0.10m, 5000);
            return bonus;
        }
    }
}