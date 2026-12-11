
using core.Interfaces;
using Microsoft.Extensions.Logging;

namespace core.Services
{
    public class TaskReminderJob : ITaskReminderJob
    {
        private readonly ITaskReminderRepository _repository;
        private readonly ILogger<TaskReminderJob> _logger;

        public TaskReminderJob(
            ITaskReminderRepository repository,
            ILogger<TaskReminderJob> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task SendDueRemindersAsync()
        {
            var reminders = await _repository.GetDueRemindersAsync(
                DateTime.UtcNow);

            foreach (var reminder in reminders)
            {
                _logger.LogInformation(
                    "Reminder for Task: {TaskTitle}, Task ID: {TaskId}",
                    reminder.TaskItem.Title,
                    reminder.TaskItem.Id);

                reminder.IsSent = true;
                _repository.Update(reminder);
            }

            if (reminders.Count > 0)
            {
                await _repository.SaveAsync();
            }
        }
    }
}
