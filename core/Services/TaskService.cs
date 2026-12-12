
using AutoMapper;
using ClosedXML.Excel;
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

        public async Task<byte[]> ExportTasksToExcelAsync(
            TaskFilterResource filter)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException();

            var tasks = await _taskRepository.GetTasksForExportAsync(
                userId,
                filter.Title,
                filter.IsCompleted,
                filter.SortBy);

            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Tasks");

            worksheet.Cell(1, 1).Value = "Title";
            worksheet.Cell(1, 2).Value = "Status";
            worksheet.Cell(1, 3).Value = "Category";
            worksheet.Cell(1, 4).Value = "Tags";
            worksheet.Cell(1, 5).Value = "Created Date";

            var header = worksheet.Range(1, 1, 1, 5);

            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.LightBlue;
            header.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            for (var i = 0; i < tasks.Count; i++)
            {
                var task = tasks[i];
                var row = i + 2;

                worksheet.Cell(row, 1).Value = task.Title;
                worksheet.Cell(row, 2).Value =
                    task.IsCompleted ? "Completed" : "Pending";
                worksheet.Cell(row, 3).Value =
                    task.Category?.Name ?? string.Empty;

                worksheet.Cell(row, 4).Value = string.Join(
                    ", ",
                    task.TaskTags
                        .Where(tt => tt.Tag != null)
                        .Select(tt => tt.Tag.Name));

                worksheet.Cell(row, 5).Value = task.CreatedAt;
                worksheet.Cell(row, 5).Style.DateFormat.Format =
                    "yyyy-MM-dd HH:mm";
            }

            worksheet.Columns().AdjustToContents();
            worksheet.SheetView.FreezeRows(1);
            worksheet.RangeUsed()?.SetAutoFilter();

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }
    }
}
