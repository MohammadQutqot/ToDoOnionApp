
using Infra;
using Microsoft.EntityFrameworkCore;

namespace API.Jobs
{
    public class TaskReminderJob
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TaskReminderJob> _logger;

        public TaskReminderJob(
            AppDbContext context,
            ILogger<TaskReminderJob> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SendDueRemindersAsync()
        {
            var now = DateTime.Now;

            var reminders = await _context.TaskReminders
                .Include(r => r.TaskItem)
                .Where(r =>
                    !r.IsSent &&
                    r.RemindAt <= now &&
                    !r.TaskItem.IsCompleted)
                .ToListAsync();

            foreach (var reminder in reminders)
            {
                _logger.LogInformation(
                    "Reminder for Task: {TaskTitle}, Task ID: {TaskId}",
                    reminder.TaskItem.Title,
                    reminder.TaskItem.Id);

                reminder.IsSent = true;
            }

            if (reminders.Count > 0)
            {
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "{Count} task reminders processed.",
                    reminders.Count);
            }
        }
    }
}
