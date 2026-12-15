
using core.Entities;
using core.Interfaces;
using core.Specifications;

namespace Infra
{
    public class TaskRepository : GenericRepository<TaskItem>, ITaskRepository
    {
        public TaskRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetListAsync(
            string userId,
            string? title,
            bool? isCompleted,
            string? sortBy,
            int pageNumber,
            int pageSize)
        {
            var builder = BuildTasksSpecification(
                userId,
                title,
                isCompleted,
                sortBy);

            var totalCount = await CountAsync(builder.Build());

            var specification = builder
                .ApplyPaging(pageNumber, pageSize)
                .Build();

            var items = await GetAsync(specification);

            return (items, totalCount);
        }

        public async Task<IReadOnlyList<TaskItem>> GetTasksForExportAsync(
            string userId,
            string? title,
            bool? isCompleted,
            string? sortBy)
        {
            var specification = BuildTasksSpecification(
                    userId,
                    title,
                    isCompleted,
                    sortBy)
                .AddInclude("Category")
                .AddInclude("TaskTags.Tag")
                .Build();

            return await GetAsync(specification);
        }

        private SpecificationBuilder<TaskItem> BuildTasksSpecification(
            string userId,
            string? title,
            bool? isCompleted,
            string? sortBy)
        {
            var builder = new SpecificationBuilder<TaskItem>(
                    t => t.UserId == userId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(title))
            {
                builder.Where(t => t.Title.Contains(title));
            }

            if (isCompleted.HasValue)
            {
                var completed = isCompleted.Value;

                builder.Where(t => t.IsCompleted == completed);
            }

            switch (sortBy?.ToLower())
            {
                case "title":
                    builder.OrderBy(t => t.Title);
                    break;

                case "title_desc":
                    builder.OrderByDescending(t => t.Title);
                    break;

                case "id_desc":
                    builder.OrderByDescending(t => t.Id);
                    break;

                default:
                    builder.OrderBy(t => t.Id);
                    break;
            }

            return builder;
        }
    }
}
