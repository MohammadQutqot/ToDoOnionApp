
using core.Entities;
using core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace core.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogService(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public async Task<List<AuditLog>> GetTaskHistoryAsync(int taskId)
        {
            return await _auditLogRepository.GetTaskHistoryAsync(taskId);
        }
    }
}
