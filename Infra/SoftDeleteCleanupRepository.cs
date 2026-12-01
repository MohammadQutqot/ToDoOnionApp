
using core.Entities;
using core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class SoftDeleteCleanupRepository : ISoftDeleteCleanupRepository
    {
        private readonly AppDbContext _context;

        public SoftDeleteCleanupRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> DeleteExpiredRecordsAsync(DateTime cutoffDate)
        {
            var totalDeleted = 0;

            totalDeleted += await _context.Tasks
                .IgnoreQueryFilters()
                .Where(x => x.IsDeleted && x.UpdatedAt <= cutoffDate)
                .ExecuteDeleteAsync();

            totalDeleted += await _context.Categories
                .IgnoreQueryFilters()
                .Where(x => x.IsDeleted && x.UpdatedAt <= cutoffDate)
                .ExecuteDeleteAsync();

            totalDeleted += await _context.TaskReminders
                .IgnoreQueryFilters()
                .Where(x => x.IsDeleted && x.UpdatedAt <= cutoffDate)
                .ExecuteDeleteAsync();

            totalDeleted += await _context.Tags
                .IgnoreQueryFilters()
                .Where(x => x.IsDeleted && x.UpdatedAt <= cutoffDate)
                .ExecuteDeleteAsync();

            totalDeleted += await _context.TaskTags
                .IgnoreQueryFilters()
                .Where(x => x.IsDeleted && x.UpdatedAt <= cutoffDate)
                .ExecuteDeleteAsync();

            return totalDeleted;
        }
    }
}
