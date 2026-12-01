
using core.Constants;
using core.Interfaces;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = Policies.AdminOnly)]
    public class JobsController : ControllerBase
    {
        [HttpPost("test-reminder")]
        public IActionResult TestReminder()
        {
            var jobId = BackgroundJob.Enqueue<ITaskReminderJob>(
                job => job.SendDueRemindersAsync());

            return Ok(new
            {
                Message = "Background job has been queued successfully.",
                JobId = jobId
            });
        }
    }
}
