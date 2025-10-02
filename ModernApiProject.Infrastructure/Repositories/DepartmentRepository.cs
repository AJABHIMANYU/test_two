using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Department> GetByIdAsync(int deptId)
        {
            return await _context.Set<Department>().FindAsync(deptId);
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Set<Department>().ToListAsync();
        }

        public async Task AddAsync(Department department)
        {
            await _context.Set<Department>().AddAsync(department);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Department department)
        {
            _context.Entry(department).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int deptId)
        {
            var department = await GetByIdAsync(deptId);
            if (department != null)
            {
                _context.Set<Department>().Remove(department);
                await _context.SaveChangesAsync();
            }
        }
    }
}