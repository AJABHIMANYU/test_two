using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProject.Domain.Entities;

namespace ModernApiProject.Domain.Repositories
{
    public interface IAuditLogRepository
    {
        Task<AuditLog> GetByIdAsync(int logId);
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task AddAsync(AuditLog auditLog);
        Task UpdateAsync(AuditLog auditLog);
        Task DeleteAsync(int logId);
    }
}