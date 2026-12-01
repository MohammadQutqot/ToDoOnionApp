
using core.Interfaces;

namespace core.Services
{
    public class SoftDeleteCleanupJob : ISoftDeleteCleanupJob
    {
        private readonly ISoftDeleteCleanupRepository _repository;

        public SoftDeleteCleanupJob(
            ISoftDeleteCleanupRepository repository)
        {
            _repository = repository;
        }

        public async Task CleanupAsync()
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-1);

            await _repository.DeleteExpiredRecordsAsync(cutoffDate);
        }
    }
}
