using System;
using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Application.Services
{
    public class ProjectMgmtPkgService : IProjectMgmtPkgService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IEmployeeProjectRepository _employeeProjectRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public ProjectMgmtPkgService(IProjectRepository projectRepository, IEmployeeProjectRepository employeeProjectRepository, IAuditLogRepository auditLogRepository)
        {
            _projectRepository = projectRepository;
            _employeeProjectRepository = employeeProjectRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task LogActionAsync(int projectId, string action, string details, string user)
        {
            var auditLog = new AuditLog
            {
                ProjectId = projectId,
                Action = action,
                Details = details,
                LogDate = DateTime.UtcNow,
                LogUser = user
            };
            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task CreateProjectAsync(string projectName, int deptId)
        {
            var project = new Project
            {
                ProjectName = projectName,
                DeptId = deptId
            };
            await _projectRepository.AddAsync(project);
            await LogActionAsync(project.ProjectId, "CREATE_PROJ", $"Created project {projectName} in dept {deptId}", "SYSTEM");
        }

        public async Task<ProjectDto> ReadProjectAsync(int projectId)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                throw new Exception($"Project ID {projectId} not found");
            }
            return new ProjectDto
            {
                ProjectId = project.ProjectId,
                ProjectName = project.ProjectName,
                DeptId = project.DeptId
            };
        }

        public async Task UpdateProjectAsync(int projectId, string projectName, int deptId)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                throw new Exception($"Project ID {projectId} not found");
            }
            project.ProjectName = projectName;
            project.DeptId = deptId;
            await _projectRepository.UpdateAsync(project);
            await LogActionAsync(projectId, "UPDATE_PROJ", $"Updated project to {projectName} in dept {deptId}", "SYSTEM");
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            await _employeeProjectRepository.DeleteAsync(projectId);
            await _projectRepository.DeleteAsync(projectId);
            await LogActionAsync(projectId, "DELETE_PROJ", "Deleted project", "SYSTEM");
        }

        public async Task AssignEmployeeToProjectAsync(int empId, int projectId)
        {
            var employeeProject = new EmployeeProject
            {
                EmpId = empId,
                ProjectId = projectId
            };
            await _employeeProjectRepository.AddAsync(employeeProject);
            await LogActionAsync(projectId, "ASSIGN_EMP", $"Assigned employee {empId} to project {projectId}", "SYSTEM");
        }

        public async Task RemoveEmployeeFromProjectAsync(int empId, int projectId)
        {
            await _employeeProjectRepository.DeleteAsync(empId, projectId);
            await LogActionAsync(projectId, "REMOVE_EMP", $"Removed employee {empId} from project {projectId}", "SYSTEM");
        }
    }
}