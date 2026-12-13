
using AutoMapper;
using core.Entities;
using core.Interfaces;
using core.Resources;

namespace core.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public TaskService(
            ITaskRepository taskRepository,
            IMapper mapper,
            ICurrentUserService currentUserService)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        private async Task<TaskItem?> GetUserTaskAsync(int id)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
                return null;

            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null || task.UserId != userId)
                return null;

            return task;
        }

        public async Task<PagedResult<TaskReadResource>> GetListAsync(
            TaskFilterResource filter)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
                return new PagedResult<TaskReadResource>();

            var pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;

            var pageSize = filter.PageSize < 1
                ? 10
                : Math.Min(filter.PageSize, 50);

            var (tasks, totalCount) = await _taskRepository.GetListAsync(
                userId,
                filter.Title,
                filter.IsCompleted,
                filter.SortBy,
                pageNumber,
                pageSize);

            return new PagedResult<TaskReadResource>
            {
                Items = _mapper.Map<List<TaskReadResource>>(tasks),
                TotalCount = totalCount
            };
        }

        public async Task<List<TaskReadResource>> CreateAsync(
            TaskInsertResource[] resources)
        {
            var userId = _currentUserService.UserId;
            var createdTasks = new List<TaskItem>();

            foreach (var res in resources)
            {
                var task = new TaskItem
                {
                    Title = res.Title,
                    IsCompleted = res.IsCompleted,
                    UserId = userId
                };

                await _taskRepository.AddAsync(task);
                createdTasks.Add(task);
            }

            await _taskRepository.SaveAsync();

            return _mapper.Map<List<TaskReadResource>>(createdTasks);
        }

        public async Task<TaskReadResource?> GetByIdAsync(int id)
        {
            var task = await GetUserTaskAsync(id);

            return task == null
                ? null
                : _mapper.Map<TaskReadResource>(task);
        }

        public async Task<bool> UpdateAsync(
            int id,
            TaskUpdateResource updateResource)
        {
            var task = await GetUserTaskAsync(id);

            if (task == null)
                return false;

            _mapper.Map(updateResource, task);

            _taskRepository.Update(task);
            await _taskRepository.SaveAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await GetUserTaskAsync(id);

            if (task == null)
                return false;

            _taskRepository.Delete(task);
            await _taskRepository.SaveAsync();

            return true;
        }

        public async Task<List<TaskItem>> GetTasksForExportAsync(
            TaskFilterResource filter)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
                return new List<TaskItem>();

            var tasks = await _taskRepository.GetTasksForExportAsync(
                userId,
                filter.Title,
                filter.IsCompleted,
                filter.SortBy);

            return tasks.ToList();
        }
    }
}
