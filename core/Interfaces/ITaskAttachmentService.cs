using core.Entities;

namespace core.Interfaces
{
    public interface ITaskAttachmentService
    {
        Task<TaskAttachment?> UploadAsync(
            int taskId,
            string fileName,
            string contentType,
            long fileSize,
            Stream fileStream);

        Task<List<TaskAttachment>> GetByTaskIdAsync(int taskId);

        Task<TaskAttachment?> GetByIdAsync(int attachmentId);

        Task<bool> DeleteAsync(int attachmentId);
    }
}