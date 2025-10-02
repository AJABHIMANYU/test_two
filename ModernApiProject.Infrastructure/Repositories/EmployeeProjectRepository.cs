using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class EmployeeProjectRepository : IEmployeeProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeProjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeProject> GetByIdAsync(int empId, int projectId)
        {
            return await _context.Set<EmployeeProject>().FindAsync(empId, projectId);
        }

        public async Task<IEnumerable<EmployeeProject>> GetAllAsync()
        {
            return await _context.Set<EmployeeProject>().ToListAsync();
        }

        public async Task AddAsync(EmployeeProject employeeProject)
        {
            await _context.Set<EmployeeProject>().AddAsync(employeeProject);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(EmployeeProject employeeProject)
        {
            _context.Entry(employeeProject).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int empId, int projectId)
        {
            var employeeProject = await GetByIdAsync(empId, projectId);
            if (employeeProject != null)
            {
                _context.Set<EmployeeProject>().Remove(employeeProject);
                await _context.SaveChangesAsync();
            }
        }
    }
}