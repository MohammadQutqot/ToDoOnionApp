using core.Entities;

namespace core.Interfaces
{
    public interface ITaskAttachmentRepository : IRepository<TaskAttachment>
    {
        Task<List<TaskAttachment>> GetByTaskIdAsync(int taskId);
       
    }
}