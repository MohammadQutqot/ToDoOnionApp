
using core.Entities;

namespace core.Interfaces
{
    public interface ITaskReminderRepository : IRepository<TaskReminder>
    {
        Task<List<TaskReminder>> GetDueRemindersAsync(DateTime utcNow);
    }
}
