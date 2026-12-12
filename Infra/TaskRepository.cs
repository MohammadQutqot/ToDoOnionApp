
using core.Entities;
using core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class TaskRepository : GenericRepository<TaskItem>, ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetListAsync(
            string userId,
            string? title,
            bool? isCompleted,
            string? sortBy,
            int pageNumber,
            int pageSize)
        {
            var query = BuildTasksQuery(userId, title, isCompleted, sortBy);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<IReadOnlyList<TaskItem>> GetTasksForExportAsync(
            string userId,
            string? title,
            bool? isCompleted,
            string? sortBy)
        {
            return await BuildTasksQuery(userId, title, isCompleted, sortBy)
                .Include(t => t.Category)
                .Include(t => t.TaskTags)
                    .ThenInclude(tt => tt.Tag)
                .ToListAsync();
        }

        private IQueryable<TaskItem> BuildTasksQuery(
            string userId,
            string? title,
            bool? isCompleted,
            string? sortBy)
        {
            var query = _context.Tasks
                .AsNoTracking()
                .Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(title))
            {
                query = query.Where(t => t.Title.Contains(title));
            }

            if (isCompleted.HasValue)
            {
                query = query.Where(t => t.IsCompleted == isCompleted.Value);
            }

            query = sortBy?.ToLower() switch
            {
                "title" => query.OrderBy(t => t.Title),
                "title_desc" => query.OrderByDescending(t => t.Title),
                "id" => query.OrderBy(t => t.Id),
                "id_desc" => query.OrderByDescending(t => t.Id),
                _ => query.OrderBy(t => t.Id)
            };

            return query;
        }
    }
}
