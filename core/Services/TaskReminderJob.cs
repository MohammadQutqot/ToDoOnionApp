
using core.Interfaces;
using Microsoft.Extensions.Logging;

namespace core.Services
{
    public class TaskReminderJob : ITaskReminderJob
    {
        private readonly ITaskReminderRepository _reminderRepository;
        private readonly ILogger<TaskReminderJob> _logger;

        public TaskReminderJob(
            ITaskReminderRepository reminderRepository,
            ILogger<TaskReminderJob> logger)
        {
            _reminderRepository = reminderRepository;
            _logger = logger;
        }

        public async Task SendDueRemindersAsync()
        {
            var reminders = await _reminderRepository
                .GetDueRemindersAsync(DateTime.UtcNow);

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
                await _reminderRepository.SaveChangesAsync();

                _logger.LogInformation(
                    "{Count} task reminders processed.",
                    reminders.Count);
            }
        }
    }
}
