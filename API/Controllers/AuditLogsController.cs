
using core.Constants;
using core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Policies.AdminOnly)]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet("task/{taskId}")]
        public async Task<IActionResult> GetTaskHistory(int taskId)
        {
            if (taskId <= 0)
            {
                return BadRequest("Invalid task ID.");
            }

            var history = await _auditLogService.GetTaskHistoryAsync(taskId);

            return Ok(history);
        }
    }
}
