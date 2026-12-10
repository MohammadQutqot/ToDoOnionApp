
using core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace core.Interfaces
{
    public interface IAuditLogService
    {
        Task<List<AuditLog>> GetTaskHistoryAsync(int taskId);
    }
}
