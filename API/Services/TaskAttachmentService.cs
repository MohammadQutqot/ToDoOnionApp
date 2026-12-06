
using core.Entities;
using core.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace API.Services
{
    public class TaskAttachmentService : ITaskAttachmentService
    {
        private readonly ITaskAttachmentRepository _attachmentRepository;
        private readonly ITaskRepository _taskRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 10 * 1024 * 1024;

        private static readonly string[] AllowedExtensions =
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx",
            ".ppt", ".pptx", ".txt", ".png", ".jpg",
            ".jpeg", ".gif", ".webp"
        };

        public TaskAttachmentService(
            ITaskAttachmentRepository attachmentRepository,
            ITaskRepository taskRepository,
            ICurrentUserService currentUserService,
            IWebHostEnvironment environment)
        {
            _attachmentRepository = attachmentRepository;
            _taskRepository = taskRepository;
            _currentUserService = currentUserService;
            _environment = environment;
        }

        public async Task<TaskAttachment?> UploadAsync(
            int taskId,
            string fileName,
            string contentType,
            long fileSize,
            Stream fileStream)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
                return null;

            var task = await _taskRepository.GetByIdAsync(taskId);

            if (task == null || task.UserId != userId)
                return null;

            if (fileSize <= 0 || fileSize > MaxFileSize)
                throw new InvalidOperationException(
                    "File size must be between 1 byte and 10 MB.");

            var safeFileName = Path.GetFileName(fileName);
            var extension = Path.GetExtension(safeFileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    "This file type is not allowed.");

            var storedFileName = $"{Guid.NewGuid()}{extension}";

            var uploadsFolder = Path.Combine(
                _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
                "uploads",
                "tasks",
                taskId.ToString());

            Directory.CreateDirectory(uploadsFolder);

            var fullPath = Path.Combine(uploadsFolder, storedFileName);

            await using (var file = new FileStream(fullPath, FileMode.Create))
            {
                await fileStream.CopyToAsync(file);
            }

            var attachment = new TaskAttachment
            {
                FileName = safeFileName,
                StoredFileName = storedFileName,
                ContentType = contentType,
                FileSize = fileSize,
                FilePath = Path.Combine(
                    "uploads", "tasks", taskId.ToString(), storedFileName)
            };

            attachment.TaskItemId = taskId;

            await _attachmentRepository.AddAsync(attachment);
            await _attachmentRepository.SaveAsync();

            return attachment;
        }

        public async Task<List<TaskAttachment>> GetByTaskIdAsync(int taskId)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
                return new List<TaskAttachment>();

            var task = await _taskRepository.GetByIdAsync(taskId);

            if (task == null || task.UserId != userId)
                return new List<TaskAttachment>();

            return await _attachmentRepository.GetByTaskIdAsync(taskId);
        }

        public async Task<TaskAttachment?> GetByIdAsync(int attachmentId)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
                return null;

            var attachment = await _attachmentRepository.GetByIdAsync(attachmentId);

            if (attachment == null)
                return null;

            var task = await _taskRepository.GetByIdAsync(
                attachment.TaskItemId);

            if (task == null || task.UserId != userId)
                return null;

            return attachment;
        }

        public async Task<bool> DeleteAsync(int attachmentId)
        {
            var attachment = await GetByIdAsync(attachmentId);

            if (attachment == null)
                return false;

            var fullPath = Path.Combine(
                _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
                attachment.FilePath);

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            _attachmentRepository.Delete(attachment);
            await _attachmentRepository.SaveAsync();

            return true;
        }
    }
}
