
using core.Entities;

namespace core.Interfaces
{
    public interface ITaskReminderRepository
    {
        Task<List<TaskReminder>> GetDueRemindersAsync(DateTime utcNow);

        Task SaveChangesAsync();
    }
}
