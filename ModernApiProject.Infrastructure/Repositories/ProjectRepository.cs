using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Project> GetByIdAsync(int projectId)
        {
            return await _context.Set<Project>().FindAsync(projectId);
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Set<Project>().ToListAsync();
        }

        public async Task AddAsync(Project project)
        {
            await _context.Set<Project>().AddAsync(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Project project)
        {
            _context.Entry(project).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int projectId)
        {
            var project = await GetByIdAsync(projectId);
            if (project != null)
            {
                _context.Set<Project>().Remove(project);
                await _context.SaveChangesAsync();
            }
        }
    }
}