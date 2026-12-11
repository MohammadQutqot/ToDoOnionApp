
using core.Entities;
using core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AppDbContext _context;

        public AuditLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AuditLog>> GetTaskHistoryAsync(int taskId)
        {
            return await _context.AuditLogs
                .Where(a =>
                    a.EntityName == "TaskItem" &&
                    a.EntityId == taskId.ToString())
                .OrderByDescending(a => a.ChangedAt)
                .ToListAsync();
        }
    }
}
