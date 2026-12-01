
namespace core.Interfaces
{
    public interface ISoftDeleteCleanupRepository
    {
        Task<int> DeleteExpiredRecordsAsync(DateTime cutoffDate);
    }
}
