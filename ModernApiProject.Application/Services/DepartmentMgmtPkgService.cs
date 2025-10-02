using System;
using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Application.Services
{
    public class DepartmentMgmtPkgService : IDepartmentMgmtPkgService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IEmployeeProjectRepository _employeeProjectRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public DepartmentMgmtPkgService(IDepartmentRepository departmentRepository, IProjectRepository projectRepository, IEmployeeProjectRepository employeeProjectRepository, IAuditLogRepository auditLogRepository)
        {
            _departmentRepository = departmentRepository;
            _projectRepository = projectRepository;
            _employeeProjectRepository = employeeProjectRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task LogActionAsync(int deptId, string action, string details, string user)
        {
            var auditLog = new AuditLog
            {
                DeptId = deptId,
                Action = action,
                Details = details,
                LogDate = DateTime.UtcNow,
                LogUser = user
            };
            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task CreateDepartmentAsync(string deptName, string location)
        {
            var department = new Department
            {
                DeptName = deptName,
                Location = location
            };
            await _departmentRepository.AddAsync(department);
            await LogActionAsync(department.DeptId, "CREATE_DEPT", $"Created department {deptName} at {location}", "SYSTEM");
        }

        public async Task<DepartmentDto> ReadDepartmentAsync(int deptId)
        {
            var department = await _departmentRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new Exception($"Department ID {deptId} not found");
            }
            return new DepartmentDto
            {
                DeptId = department.DeptId,
                DeptName = department.DeptName,
                Location = department.Location
            };
        }

        public async Task UpdateDepartmentAsync(int deptId, string deptName, string location)
        {
            var department = await _departmentRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new Exception($"Department ID {deptId} not found");
            }
            department.DeptName = deptName;
            department.Location = location;
            await _departmentRepository.UpdateAsync(department);
            await LogActionAsync(deptId, "UPDATE_DEPT", $"Updated department to {deptName} at {location}", "SYSTEM");
        }

        public async Task DeleteDepartmentAsync(int deptId)
        {
            var department = await _departmentRepository.GetByIdAsync(deptId);
            if (department == null)
            {
                throw new Exception($"Department ID {deptId} not found");
            }

            var projects = await _projectRepository.GetAllAsync();
            foreach (var project in projects)
            {
                if (project.DeptId == deptId)
                {
                    await _employeeProjectRepository.DeleteAsync(project.ProjectId, deptId);
                    await _projectRepository.DeleteAsync(project.ProjectId);
                }
            }

            await _departmentRepository.DeleteAsync(deptId);
            await LogActionAsync(deptId, "DELETE_DEPT", "Deleted department", "SYSTEM");
        }
    }
}