using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly ApplicationDbContext _context;

        public AuditLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AuditLog> GetByIdAsync(int logId)
        {
            return await _context.Set<AuditLog>().FindAsync(logId);
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            return await _context.Set<AuditLog>().ToListAsync();
        }

        public async Task AddAsync(AuditLog auditLog)
        {
            await _context.Set<AuditLog>().AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AuditLog auditLog)
        {
            _context.Entry(auditLog).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int logId)
        {
            var auditLog = await GetByIdAsync(logId);
            if (auditLog != null)
            {
                _context.Set<AuditLog>().Remove(auditLog);
                await _context.SaveChangesAsync();
            }
        }
    }
}