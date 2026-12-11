using core.Entities;
using core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class TaskAttachmentRepository
        : GenericRepository<TaskAttachment>, ITaskAttachmentRepository
    {
        private readonly AppDbContext _context;

        public TaskAttachmentRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<List<TaskAttachment>> GetByTaskIdAsync(int taskId)
        {
            return await _context.TaskAttachments
                .Where(a => a.TaskItemId == taskId)
                .ToListAsync();
        }
    }
}