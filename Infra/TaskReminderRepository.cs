
using core.Entities;
using core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class TaskReminderRepository : GenericRepository<TaskReminder>, ITaskReminderRepository
    {
        private readonly AppDbContext _context;

        public TaskReminderRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<TaskReminder>> GetDueRemindersAsync(DateTime utcNow)
        {
            return await _context.TaskReminders
                .Include(r => r.TaskItem)
                .Where(r =>
                    !r.IsSent &&
                    r.RemindAt <= utcNow &&
                    !r.TaskItem.IsCompleted)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
