
namespace core.Interfaces
{
    public interface ISoftDeleteCleanupJob
    {
        Task CleanupAsync();
    }
}
