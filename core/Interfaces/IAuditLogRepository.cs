
using core.Entities;

namespace core.Interfaces
{
    public interface IAuditLogRepository
    {
        Task<List<AuditLog>> GetTaskHistoryAsync(int taskId);
    }
}
